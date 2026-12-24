using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace InspectorHelper
{
    public enum Lang { English, Russian }

    [BepInPlugin("local.contrabandpolice.inspectorhelper", "Inspector Helper", Version)]
    public class Plugin : BasePlugin
    {
        public const string Version = "1.0.0"; // must equal the release tag without "v"

        internal static ManualLogSource L;
        internal static ConfigEntry<Lang> Language;
        internal static ConfigEntry<bool> Inspector, Esp, EspFriendly, EspItems, Debug, AutoUpdate;
        internal static ConfigEntry<KeyCode> KeyInspector, KeyEsp, KeyFill, KeyDebug, KeyLanguage;
        internal static ConfigEntry<float> EspRange, ItemRange;
        internal static ConfigEntry<int> FontSize;

        public override void Load()
        {
            L = Log;
            Language = Config.Bind("Look", "Language", Lang.English, "Overlay language / Язык");
            FontSize = Config.Bind("Look", "FontSize", 15, "Text size on a 1080p screen, scales with resolution");
            Inspector = Config.Bind("Features", "Inspector", true, "Stash markers and the list of document mistakes");
            Esp = Config.Bind("Features", "ESP", true, "Enemies on screen");
            EspFriendly = Config.Bind("Features", "ESPFriendly", false, "Also show police and civilians");
            EspItems = Config.Bind("Features", "ESPItems", true, "Also show nearby weapons, ammo and grenades");
            Debug = Config.Bind("Features", "DebugLine", false, "Diagnostic line at the top");
            AutoUpdate = Config.Bind("Updates", "AutoUpdate", true, "Check GitHub for a new version on start and install it");
            const string keys = "F1-F12, letters, digits, Insert, Delete, Home, End, PageUp, PageDown";
            KeyInspector = Config.Bind("Keys", "Inspector", KeyCode.F6, keys);
            KeyEsp = Config.Bind("Keys", "ESP", KeyCode.F7, keys);
            KeyFill = Config.Bind("Keys", "AutoFill", KeyCode.F8, keys);
            KeyLanguage = Config.Bind("Keys", "Language", KeyCode.F9, keys);
            KeyDebug = Config.Bind("Keys", "Debug", KeyCode.F10, keys);
            EspRange = Config.Bind("ESP", "Range", 300f, "Range in meters");
            ItemRange = Config.Bind("ESP", "ItemRange", 25f, "Item range in meters");
            AddComponent<Overlay>();
            Log.LogInfo("Inspector Helper " + Version + " loaded, Unity " + Application.unityVersion + ", game " + Application.version);
            Updater.Start(typeof(Plugin).Assembly.Location, Version, AutoUpdate.Value, m => Log.LogInfo(m));
        }
    }
}
