using ChorbyModManager.Core.Mods;
using Microsoft.Win32;
using Ookii.Dialogs.Wpf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace ChorbyModManager.Core.Mods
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
                    EnableDebugLogging = true,
                    SecretFavoriteStyle = false
                };

                if (config.GamePath == null)
                {
                    MessageBoxResult result = MessageBox.Show("Do you want to find it manually?", "Game path not found!", MessageBoxButton.YesNo);

                    if (result == MessageBoxResult.Yes)
                    {
                        VistaFolderBrowserDialog dialog = new VistaFolderBrowserDialog
                        {
                            Description = "Select Content Warning .exe folder",
                            UseDescriptionForTitle = true
                        };

                        bool? result2 = dialog.ShowDialog();

                        if (result2.HasValue && result2.Value)
                        {
                            if (dialog.SelectedPath != null && File.Exists(Path.Combine(dialog.SelectedPath, "Content Warning.exe")))
                            {
                                ConfigHandler.config.GamePath = dialog.SelectedPath;

                                MessageBox.Show("Successfully set game path!", "Set game path!");
                            }
                            else
                            {
                                MessageBox.Show("Failed to find game! Try again in the Options tab!", "Game path not found!");
                            }
                        }
                    }
                }

                Save();
            }

            if (config.GamePath != null && Directory.Exists(config.GamePath) && File.Exists(Path.Combine(config.GamePath, "Content Warning.exe")))
            {
                Helpers.pluginPath = Path.Combine(config.GamePath, "Plugins");
                Helpers.localPath = Path.Combine(config.GamePath, "Locals");

                if (!Directory.Exists(Helpers.localPath))
                    Directory.CreateDirectory(Helpers.localPath);

                if (Directory.Exists(Helpers.pluginPath))
                {
                    MainWindow.ResetPlugins();
                } 
                else Directory.CreateDirectory(Helpers.pluginPath);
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
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam"))
                {
                    if (key?.GetValue("InstallPath") is string path64 && Directory.Exists(path64))
                        return path64;
                }

                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Valve\Steam"))
                {
                    if (key?.GetValue("InstallPath") is string path32 && Directory.Exists(path32))
                        return path32;
                }

                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
                {
                    if (key?.GetValue("SteamPath") is string pathCu && Directory.Exists(pathCu))
                        return pathCu.Replace('/', '\\');
                }
            }
            catch
            {
                Logger.LogError("Steam not found! Could not set Content Warning path");
            }

            return null;
        }

        private static List<string> GetLibraryFolders(string steamPath)
        {
            List<string> libs = new List<string> { steamPath };

            string vdfPath = Path.Combine(steamPath, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(vdfPath)) return libs;

            try
            {
                foreach (string line in File.ReadAllLines(vdfPath))
                {
                    string trimmed = line.Trim();
                    if (!trimmed.StartsWith("\"path\""))
                        continue;

                    string[] parts = trimmed.Split('"');
                    if (parts.Length >= 4)
                    {
                        string rawPath = parts[3].Replace(@"\\", @"\");
                        if (Directory.Exists(rawPath) && !libs.Contains(rawPath))
                            libs.Add(rawPath);
                    }
                }
            }
            catch
            {
                Logger.LogError("VDF error! Falling back to default Steam path..");
            }

            return libs;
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
                    if (parts.Length >= 4)
                        return parts[3];
                }
            }
            catch { }

            return null;
        }
    }

    public class Config
    {
        public string GamePath { get; set; }
        public bool EnableDebugLogging { get; set; }
        public bool SecretFavoriteStyle { get; set; }
    }
}
