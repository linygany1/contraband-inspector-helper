using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace InspectorHelper
{
    public class Overlay : MonoBehaviour
    {
        public Overlay(IntPtr p) : base(p) { }

        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);

        struct Mark { public Transform Tr; public string Text; public Color Color; }
        struct Person { public Human H; public Transform Head; public string Name; public Color Color; }

        readonly List<Mark> stashes = new(), items = new();
        readonly List<Person> people = new();
        readonly List<string> panel = new();
        readonly HashSet<int> down = new();
        readonly HashSet<string> logged = new();
        float nextFast, nextSlow, toastUntil;
        string toast = "", debug = "";
        Vehicle2 vehicle;
        GUIStyle style;
        static readonly Color Red = new(1f, .3f, .25f), Yellow = new(1f, .85f, .2f), Green = new(.45f, 1f, .5f),
            Blue = new(.45f, .75f, 1f), Orange = new(1f, .6f, .15f);

        void Update()
        {
            if (Pressed(Plugin.KeyInspector.Value)) Toggle(Plugin.Inspector, Names.T("Inspector helper", "Помощник инспектора"));
            if (Pressed(Plugin.KeyEsp.Value)) Toggle(Plugin.Esp, "ESP");
            if (Pressed(Plugin.KeyDebug.Value)) Toggle(Plugin.Debug, Names.T("Debug line", "Отладка"));
            if (Pressed(Plugin.KeyFill.Value)) Safe("fill", Fill);

            if (Pressed(Plugin.KeyLanguage.Value))
            {
                Plugin.Language.Value = Plugin.Language.Value == Lang.Russian ? Lang.English : Lang.Russian;
                nextFast = nextSlow = 0;
                Toast(Names.T("Language: English", "Язык: русский"));
            }
            var news = Updater.Installed;
            if (news != null) { Updater.Installed = null; Toast(Names.T("Inspector Helper " + news + " installed, restart the game to use it", "Inspector Helper " + news + " установлен, перезапусти игру"), 10f); }

            float now = Time.unscaledTime;
            if (now >= nextFast) { nextFast = now + .25f; Safe("vehicle", FindVehicle); Safe("stash", ScanStashes); Safe("people", ScanPeople); }
            if (now >= nextSlow) { nextSlow = now + 1f; Safe("report", BuildPanel); Safe("items", ScanItems); }
        }

        // ---------- data ----------
        void FindVehicle()
        {
            vehicle = null;
            var z = Refs.inspectionZone;
            if (z == null || z.mVehiclesOnPostSpace == null) return;
            var v = z.GetStartedInspectionVehicle();
            if (v == null) v = z.GetInspectionVehicle();
            if (v != null && v.io != null) vehicle = v;
        }

        void ScanStashes()
        {
            stashes.Clear();
            if (!Plugin.Inspector.Value || vehicle == null) return;
            var list = vehicle.io.contrabandIOList;
            for (int i = 0; list != null && i < list.Count; i++)
            {
                var c = list[i];
                if (c == null || c.isDestroyed || !c.HasContraband()) continue;
                var cb = c.contraband;
                int n = c.GetAmount();
                stashes.Add(new Mark
                {
                    Tr = cb.transform, Color = Red,
                    Text = Names.Type(cb.type) + (n > 0 ? " " + n : "") + "\n" + Names.Spot(c.detailedPlacement, c.contrabandPlacement)
                });
            }
            var hidden = vehicle.io.hiddenObjectsController;
            var ex = hidden == null ? null : hidden.exposedContraband;
            for (int i = 0; ex != null && i < ex.Count; i++)
            {
                var e = ex[i];
                if (e == null || e.item == null || e.item.isInPool || e.item.wasPickedUp) continue;
                string where = e.marker == null ? "" : "\n" + Names.Spot(e.marker.detailedPlacement, e.marker.placement);
                stashes.Add(new Mark { Tr = e.item.transform, Color = Orange, Text = Title(e.item) + where });
            }
        }

        void BuildPanel()
        {
            panel.Clear();
            if (!Plugin.Inspector.Value || vehicle == null) return;
            var r = Report.Build(vehicle);
            if (r == null) return;
            foreach (var p in r.Papers) if (p.Value) panel.Add("✗ " + Names.Paper(p.Key));
            if (r.RestrictionBroken) panel.Add("✗ " + Names.Paper(PaperMistakeEntry.Type.DailyRestrictions));
            if (!string.IsNullOrEmpty(r.MissingDocument)) panel.Add(Names.T("✗ Missing document: ", "✗ Нет документа: ") + r.MissingDocument);
            if (panel.Count == 0) panel.Add(Names.T("✓ Documents are fine", "✓ Документы в порядке"));
            foreach (var p in r.Parts) panel.Add("• " + Names.Part(p.Key) + " ×" + p.Value);
        }

        void ScanPeople()
        {
            people.Clear();
            if (!Plugin.Esp.Value) return;
            var ai = Manager.ai;
            if (ai == null || ai.fractions == null || ai.mutualVis == null || PlayerPos() == null) return;
            for (int f = 1; f < ai.fractions.Length; f++)
            {
                var fr = ai.fractions[f];
                if (fr == null) continue;
                bool enemy = ai.IsEnemy(FractionType.Player, fr.type);
                var hs = fr.GetAllAliveHumans();
                for (int i = 0; i < hs.Count; i++)
                {
                    var h = hs[i];
                    if (h == null || h.arrested) continue;
                    if (!enemy && !h.isGoingToBeEnemy && !Plugin.EspFriendly.Value) continue;
                    people.Add(new Person
                    {
                        H = h, Head = h.GetHead(), Name = Names.Faction(fr.type),
                        Color = enemy ? Red : h.isGoingToBeEnemy ? Orange : fr.type == FractionType.Police ? Blue : Green
                    });
                }
            }
        }

        void ScanItems()
        {
            items.Clear();
            var me = PlayerPos();
            if (!Plugin.Esp.Value || !Plugin.EspItems.Value || Manager.items == null || me == null) return;
            var all = Manager.items.GetWorldItems();
            float r2 = Plugin.ItemRange.Value * Plugin.ItemRange.Value;
            for (int i = 0; all != null && i < all.Count; i++)
            {
                var it = all[i];
                if (it == null || it.isInPool || it.container != null) continue;
                if (it.itemID != ItemID.AmmoBox && it.itemID != ItemID.lootbag
                    && it.TryCast<ProjectileWeapon>() == null && it.TryCast<Grenade>() == null) continue;
                var tr = it.transform;
                if ((tr.position - me.Value).sqrMagnitude > r2) continue;
                items.Add(new Mark { Tr = tr, Text = Title(it), Color = Yellow });
            }
        }

        void Fill()
        {
            if (vehicle == null) { Toast(Names.T("No vehicle under inspection", "Нет машины на досмотре")); return; }
            var folder = Refs.dutyFolder;
            if (folder == null || folder.GetDriverDocuments() == null) { Toast(Names.T("Take the driver's documents first", "Сначала возьми документы водителя")); return; }
            var r = Report.Build(vehicle);
            if (r == null) { Toast(Names.T("Documents are not ready yet", "Документы ещё не готовы")); return; }
            int n = r.Apply();
            Toast(n == 0 ? Names.T("The report is already correct", "Отчёт уже заполнен верно") : Names.T("Report filled in", "Отчёт заполнен"));
            Plugin.L.LogInfo("Autofill: " + n + " changes");
        }

        static Vector3? PlayerPos()
        {
            var pm = Manager.players;
            if (pm == null || pm.mainPlayer == null) return null;
            return pm.mainPlayer.GetPosition();
        }

        static string Title(Item it)
        {
            var t = it.title;
            string s = t == null ? null : string.IsNullOrEmpty(t.translatedText) ? t.originalText : t.translatedText;
            return string.IsNullOrEmpty(s) ? it.itemID.ToString() : s;
        }

        // ---------- drawing ----------
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            Safe("draw", Draw);
        }

        void Draw()
        {
            float k = Screen.height / 1080f;
            if (style == null) style = new GUIStyle { alignment = TextAnchor.UpperCenter, wordWrap = false, richText = false };
            style.fontSize = Mathf.Max(9, Mathf.RoundToInt(Plugin.FontSize.Value * k));
            float line = style.fontSize * 1.25f;

            var camCtl = Manager.camera;
            var cam = camCtl == null ? null : camCtl.GetCamera();
            var me = PlayerPos();
            if (cam != null && me != null)
            {
                foreach (var m in stashes) DrawMark(cam, m, me.Value, line);
                foreach (var m in items) DrawMark(cam, m, me.Value, line);
                foreach (var p in people) DrawPerson(cam, p, me.Value, line, k);
            }

            float y = Screen.height * .28f;
            if (Plugin.Inspector.Value && vehicle != null && me != null)
            {
                var rows = new List<(string, Color)> { (Names.T("INSPECTION", "ДОСМОТР") + "   [" + Plugin.KeyFill.Value + "] " + Names.T("fill in the report", "заполнить отчёт"), Color.white) };
                rows.Add((stashes.Count == 0 ? Names.T("✓ No contraband", "✓ Контрабанды нет") : Names.T("✗ Stashes: ", "✗ Тайников: ") + stashes.Count, stashes.Count == 0 ? Green : Red));
                foreach (var s in stashes) rows.Add(("   " + s.Text.Replace("\n", ", "), s.Color));
                foreach (var s in panel) rows.Add((s, s[0] == '✓' ? Green : s[0] == '✗' ? Red : Yellow));
                Box(new Rect(12 * k, y - 6 * k, 380 * k, rows.Count * line + 12 * k));
                foreach (var (s, c) in rows) { Text(20 * k, y, s, c, TextAnchor.UpperLeft); y += line; }
            }
            if (Time.unscaledTime < toastUntil) Text(Screen.width / 2f, Screen.height * .2f, toast, Yellow, TextAnchor.UpperCenter);
            if (Plugin.Debug.Value)
            {
                debug = $"v{Plugin.Version} cam={(cam != null)} player={(me != null)} vehicle={(vehicle != null)} stash={stashes.Count} people={people.Count} items={items.Count} screen={Screen.width}x{Screen.height}";
                Text(12 * k, 8 * k, debug, Color.white, TextAnchor.UpperLeft);
            }
        }

        static bool Project(Camera cam, Vector3 w, out Vector2 s)
        {
            var v = cam.WorldToViewportPoint(w);
            s = new Vector2(v.x * Screen.width, (1f - v.y) * Screen.height);
            return v.z > .05f;
        }

        void DrawMark(Camera cam, Mark m, Vector3 me, float line)
        {
            if (m.Tr == null) return;
            var w = m.Tr.position;
            if (!Project(cam, w, out var s)) return;
            Fill(new Rect(s.x - 4, s.y - 4, 8, 8), m.Color);
            var parts = m.Text.Split('\n');
            for (int i = 0; i < parts.Length; i++) Text(s.x, s.y + 6 + i * line, parts[i], m.Color, TextAnchor.UpperCenter);
        }

        void DrawPerson(Camera cam, Person p, Vector3 me, float line, float k)
        {
            if (p.H == null || p.H.dead) return;
            var feet = p.H.GetPosition();
            float dist = Vector3.Distance(feet, me);
            if (dist > Plugin.EspRange.Value) return;
            var top = p.Head != null ? p.Head.position + Vector3.up * .2f : feet + Vector3.up * 1.8f;
            if (!Project(cam, feet, out var a) || !Project(cam, top, out var b)) return;
            float h = Mathf.Max(6f, Mathf.Abs(a.y - b.y)), w = h * .45f, x = (a.x + b.x) / 2 - w / 2, y = Mathf.Min(a.y, b.y);
            float t = Mathf.Max(1f, 1.5f * k);
            Fill(new Rect(x, y, w, t), p.Color); Fill(new Rect(x, y + h, w, t), p.Color);
            Fill(new Rect(x, y, t, h), p.Color); Fill(new Rect(x + w, y, t, h + t), p.Color);
            var dh = p.H.damageHandler;
            if (dh != null && dh.maxHP > 0)
            {
                float hp = Mathf.Clamp01(dh.hp / dh.maxHP);
                Fill(new Rect(x - 4 * t, y, 2 * t, h), new Color(0, 0, 0, .6f));
                Fill(new Rect(x - 4 * t, y + h * (1 - hp), 2 * t, h * hp), Color.Lerp(Red, Green, hp));
            }
            Text(a.x, y + h + 3, p.Name + " " + Mathf.RoundToInt(dist) + Names.T(" m", " м"), p.Color, TextAnchor.UpperCenter);
        }

        void Text(float x, float y, string s, Color c, TextAnchor anchor)
        {
            style.alignment = anchor;
            var r = anchor == TextAnchor.UpperLeft ? new Rect(x, y, 1600, 60) : new Rect(x - 400, y, 800, 60);
            style.normal.textColor = new Color(0, 0, 0, .9f);
            GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), s, style);
            style.normal.textColor = c;
            GUI.Label(r, s, style);
        }

        static void Fill(Rect r, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }
        static void Box(Rect r) => Fill(r, new Color(0, 0, 0, .55f));

        // ---------- helpers ----------
        void Toast(string s, float seconds = 3f) { toast = s; toastUntil = Time.unscaledTime + seconds; }
        void Toggle(BepInEx.Configuration.ConfigEntry<bool> e, string name) { e.Value = !e.Value; Toast(name + (e.Value ? Names.T(": on", ": вкл") : Names.T(": off", ": выкл"))); }

        void Safe(string where, Action a)
        {
            try { a(); }
            catch (Exception ex)
            {
                // Same error every frame would flood the log: write each one once.
                if (logged.Add(where + ex.GetType().Name + ex.Message.Split('\n')[0])) Plugin.L.LogError(where + ": " + ex);
            }
        }

        bool Pressed(KeyCode key)
        {
            int vk = Vk(key);
            if (vk == 0) return false;
            bool isDown = Application.isFocused && (GetAsyncKeyState(vk) & 0x8000) != 0;
            if (!isDown) { down.Remove(vk); return false; }
            return down.Add(vk);
        }

        static int Vk(KeyCode k)
        {
            if (k >= KeyCode.F1 && k <= KeyCode.F12) return 0x70 + (k - KeyCode.F1);
            if (k >= KeyCode.A && k <= KeyCode.Z) return 0x41 + (k - KeyCode.A);
            if (k >= KeyCode.Alpha0 && k <= KeyCode.Alpha9) return 0x30 + (k - KeyCode.Alpha0);
            return k switch
            {
                KeyCode.Insert => 0x2D, KeyCode.Delete => 0x2E, KeyCode.Home => 0x24, KeyCode.End => 0x23,
                KeyCode.PageUp => 0x21, KeyCode.PageDown => 0x22, _ => 0
            };
        }
    }
}
