using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ChorbyModManager.Core.Mods
{
    public static class ModInfoHandler
    {
        public static void Initializer()
        {
            if (File.Exists(Helpers.modsFile))
            {
                string data = File.ReadAllText(Helpers.modsFile);
                ModInfo[] check = JsonSerializer.Deserialize<ModInfo[]>(data);
                if (check != null)
                {
                    foreach (ModInfo info in check)
                    {
                        if (Fetcher.fetchedModData.ContainsKey(info.idInfo))
                            Fetcher.fetchedModData[info.idInfo].infoMod = info;
                        else
                            Fetcher.fetchedModData.Add(info.idInfo, new ModItem() { infoMod = info });
                    }
                }
            }
        }

        public static void Save()
        {
            string json = JsonSerializer.Serialize(Fetcher.fetchedModData.Values.Select(x => x.infoMod));

            File.WriteAllText(Helpers.modsFile, json);
        }
    }

    public class ModInfo
    {
        public int idInfo { get; set; }
        public bool isAdded { get; set; }
        public bool isLiked { get; set; }
        public bool isActive { get; set; }
    }
}
