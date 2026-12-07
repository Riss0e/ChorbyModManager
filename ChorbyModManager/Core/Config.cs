using ChorbyModManager.Core.Mods;
using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ChorbyModManager.Core
{
    public static class ConfigHandler
    {
        public static Config config;

        public static void Initializer()
        {
            if (File.Exists(Helpers.configFile))
            {
                string data = File.ReadAllText(Helpers.configFile);
                Config check = JsonSerializer.Deserialize<Config>(data);
                if (check != null)
                {
                    config = check;
                }
            }
            else
            {
                config = new Config()
                {
                    GamePath = FindGame(),
                    ClearPluginsOnClose = true,
                    ClearTempOnClose = true,
                    ShouldLog = true
                };

                Save();
            }

            if (config.GamePath != null && Directory.Exists(config.GamePath))
            {
                Helpers.pluginPath = Path.Combine(config.GamePath, "Plugins");

                if (!Directory.Exists(Helpers.pluginPath))
                    Directory.CreateDirectory(Helpers.pluginPath);
            }
        }

        public static void Save()
        {
            File.WriteAllText(Helpers.configFile, JsonSerializer.Serialize(config));
        }

        public static string FindGame()
        {
            string steamPath = GetSteamInstallPath();
            if (steamPath == null)
                return null;

            foreach (string libraryPath in GetLibraryFolders(steamPath))
            {
                string manifestPath = Path.Combine(libraryPath, "steamapps", "appmanifest_2881650.acf");
                if (!File.Exists(manifestPath))
                    continue;

                string installDir = ParseInstallDirFromManifest(manifestPath) ?? "Content Warning";
                string candidate = Path.Combine(libraryPath, "steamapps", "common", installDir);

                if (Directory.Exists(candidate))
                    return candidate;
            }

            return null;
        }

        private static string GetSteamInstallPath()
        {
            try
            {
                // 64-bit OS: Steam (32-bit app) registers under WOW6432Node
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam"))
                {
                    if (key?.GetValue("InstallPath") is string path64 && Directory.Exists(path64))
                        return path64;
                }

                // 32-bit OS fallback
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Valve\Steam"))
                {
                    if (key?.GetValue("InstallPath") is string path32 && Directory.Exists(path32))
                        return path32;
                }

                // Last resort: current user hive (set once Steam has run at least once)
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
                {
                    if (key?.GetValue("SteamPath") is string pathCu && Directory.Exists(pathCu))
                        return pathCu.Replace('/', '\\');
                }
            }
            catch
            {
                // Registry access can throw on locked-down systems; treat as "not found"
            }

            return null;
        }

        private static List<string> GetLibraryFolders(string steamPath)
        {
            var libraries = new List<string> { steamPath };

            string vdfPath = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(vdfPath))
                return libraries;

            try
            {
                foreach (string line in File.ReadAllLines(vdfPath))
                {
                    // Lines look like:   "path"        "D:\\SteamLibrary"
                    string trimmed = line.Trim();
                    if (!trimmed.StartsWith("\"path\""))
                        continue;

                    string[] parts = trimmed.Split('"');
                    // parts: ["", "path", "        ", "D:\\SteamLibrary", ""]
                    if (parts.Length >= 4)
                    {
                        string rawPath = parts[3].Replace(@"\\", @"\");
                        if (Directory.Exists(rawPath) && !libraries.Contains(rawPath))
                            libraries.Add(rawPath);
                    }
                }
            }
            catch
            {
                // Malformed or unreadable VDF: fall back to just the main Steam path
            }

            return libraries;
        }

        private static string ParseInstallDirFromManifest(string manifestPath)
        {
            try
            {
                foreach (string line in File.ReadAllLines(manifestPath))
                {
                    string trimmed = line.Trim();
                    if (!trimmed.StartsWith("\"installdir\""))
                        continue;

                    string[] parts = trimmed.Split('"');
                    // parts: ["", "installdir", "        ", "Content Warning", ""]
                    if (parts.Length >= 4)
                        return parts[3];
                }
            }
            catch
            {
                // ignore, caller falls back to the constant
            }

            return null;
        }

        public static bool LooksLikeGameFolder(string folderPath)
        {
            return !string.IsNullOrWhiteSpace(folderPath)
                && Directory.Exists(folderPath)
                && File.Exists(Path.Combine(folderPath, "Content Warning.exe"));
        }
    }

    public class Config
    {
        public string GamePath { get; set; }
        public bool ClearTempOnClose { get; set; }
        public bool ClearPluginsOnClose { get; set; }
        public bool ShouldLog { get; set; }
    }
}
