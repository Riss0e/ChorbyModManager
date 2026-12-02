using ChorbyModManager.Core.Mods;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ChorbyModManager.Core
{
    public static class Helpers
    {
        public static List<string> pinnedMods = new List<string>();

        public static readonly string storageModsLink = "https://raw.githubusercontent.com/Riss0e/ChorbyModManager/main/Source/Mods";
        public static readonly string storageAuthorsLink = "https://raw.githubusercontent.com/Riss0e/ChorbyModManager/main/Source/Authors";

        public static readonly string tempPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_temp");
        public static readonly string cachePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache");
        public static readonly string modsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cache", "ModInfo.json");

        public static string[] modNames;
        public static void InitializeModSearch()
        {
            if (modNames == null)
            {
                string data = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "ModInfoServer.json"));
                string[] check = JsonSerializer.Deserialize<string[]>(data);
                if (check != null)
                {
                    modNames = check;
                }
            }
        }

        public static void ToggleModAdded(ModItem item, bool added)
        {
            string id = item.id.ToString();
            string pathAdd = Path.Combine(cachePath, id);
            string pathRemove = Path.Combine(tempPath, id);

            if (added)
            {
                if (!Directory.Exists(pathRemove) || Directory.Exists(pathAdd))
                {
                    Logger.LogWarning("Mod does not exist, or already exists");
                    return;
                }

                Directory.Move(pathRemove, pathAdd);
            }
            else
            {
                if (!Directory.Exists(pathAdd))
                {
                    Logger.LogWarning("Mod does not exist");
                    return;
                }

                if (!Directory.Exists(pathRemove))
                    Directory.Delete(pathAdd, true);
                else
                    Directory.Move(pathAdd, pathRemove);
            }
        }
    }
}
