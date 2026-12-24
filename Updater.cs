using System;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;

namespace InspectorHelper
{
    /// <summary>
    /// Installs a newer release of this plugin's dll from GitHub. The running dll is locked but can be
    /// renamed, so the new file takes its place and is used from the next start.
    /// </summary>
    public static class Updater
    {
        public const string Repo = "linygany1/contraband-inspector-helper";
        const string Asset = "InspectorHelper.dll";
        public static volatile string Installed; // set once a new version is in place

        public static void Start(string dll, string version, bool enabled, Action<string> log)
        {
            try { if (File.Exists(dll + ".old")) File.Delete(dll + ".old"); } catch (Exception) { }
            if (!enabled || string.IsNullOrEmpty(dll)) return;
            Task.Run(async () =>
            {
                try { await Check(dll, version, log); }
                catch (Exception e) { log("Update check failed: " + e.Message); }
            });
        }

        public static async Task Check(string dll, string version, Action<string> log)
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("InspectorHelper-updater");
            using var doc = JsonDocument.Parse(await http.GetStringAsync("https://api.github.com/repos/" + Repo + "/releases/latest"));
            string tag = doc.RootElement.GetProperty("tag_name").GetString().TrimStart('v');
            if (!Version.TryParse(tag, out var latest) || latest <= Version.Parse(version)) { log("No update, latest release is " + tag); return; }

            foreach (var a in doc.RootElement.GetProperty("assets").EnumerateArray())
            {
                if (a.GetProperty("name").GetString() != Asset) continue;
                string digest = a.TryGetProperty("digest", out var d) ? d.GetString() : null;
                if (digest == null || !digest.StartsWith("sha256:")) { log("Update skipped: no checksum"); return; }
                var bytes = await http.GetByteArrayAsync(a.GetProperty("browser_download_url").GetString());
                if (!Convert.ToHexString(SHA256.HashData(bytes)).Equals(digest.Substring(7), StringComparison.OrdinalIgnoreCase))
                { log("Update skipped: checksum mismatch"); return; }

                File.WriteAllBytes(dll + ".new", bytes);
                File.Move(dll, dll + ".old", true);
                try { File.Move(dll + ".new", dll); }
                catch { File.Move(dll + ".old", dll); throw; }
                log("Updated to " + tag + ", restart the game");
                Installed = tag;
                return;
            }
            log("Update skipped: release " + tag + " has no " + Asset);
        }
    }
}
