using ChorbyModManager.Core.Mods;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ChorbyModManager.Core
{
    public static class Helpers
    {

        public static readonly string storageModsLink = "https://raw.githubusercontent.com/Riss0e/ChorbyModManager/main/Source/Mods";
        public static readonly string storageAuthorsLink = "https://raw.githubusercontent.com/Riss0e/ChorbyModManager/main/Source/Authors";

        public static readonly string tempPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp");
        public static readonly string cachePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cache");
        public static readonly string modsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cache", "ModInfo.json");
        public static readonly string configFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cache", "Config.json");
        public static string pluginPath;
        public static string localPath;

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

        public static void CopyMod(ModItem mod, string pathFrom, string pathTo)
        {
            if (Directory.Exists(pathFrom) && !Directory.Exists(pathTo))
            {
                Directory.CreateDirectory(pathTo);

                List<Fetcher.FetchType> load = new List<Fetcher.FetchType>();
                List<string> temp = Fetcher.fetchStrings.ToList();
                foreach (string path in Directory.GetFiles(pathFrom))
                {
                    File.Copy(path, Path.Combine(pathTo, Path.GetFileName(path)));

                    Fetcher.FetchType fetchType = (Fetcher.FetchType)temp.IndexOf(Path.GetFileName(path));
                    if (fetchType != Fetcher.FetchType.Mod)
                        load.Add(fetchType);
                }
            }
        }
    }
}
