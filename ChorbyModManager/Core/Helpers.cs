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

        public static void CopyMod(ModItem mod, string pathFrom, string pathTo, bool loadData = false)
        {
            if (Directory.Exists(pathFrom) && !Directory.Exists(pathTo))
            {
                Directory.CreateDirectory(pathTo);

                Queue<Fetcher.FetchType> load = new Queue<Fetcher.FetchType>();
                List<string> temp = Fetcher.fetchStrings.ToList();
                foreach (string path in Directory.GetFiles(pathFrom))
                {
                    File.Copy(path, Path.Combine(pathTo, Path.GetFileName(path)));

                    load.Enqueue((Fetcher.FetchType)temp.IndexOf(Path.GetFileName(path)));
                }

                Logger.Log(loadData.ToString() + load.Count.ToString());
                if (loadData)
                    Fetcher.LoadData(mod, load.ToArray());
            }
        }
    }
}
