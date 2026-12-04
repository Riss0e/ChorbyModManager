using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ChorbyModManager.Core.Mods
{
    public static class ModInfoHandler
    {
        public static Dictionary<int, ModItem> downloadedMods = new Dictionary<int, ModItem>();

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
                        ModItem item;
                        if (Fetcher.fetchedModData.ContainsKey(info.idInfo))
                            item = Fetcher.fetchedModData[info.idInfo];
                        else
                        {
                            item = new ModItem() { id = info.idInfo, infoMod = info };
                        }

                        downloadedMods.Add(item.id, item);

                        Helpers.CopyMod(item, Path.Combine(Helpers.cachePath, item.id.ToString()), Path.Combine(Helpers.tempPath, item.id.ToString()), true);
                        ModDisplayHandler.TryDisplayModLibrary(item);
                    }
                }
            }
            else
            {
                File.Create(Helpers.modsFile);
            }
        }

        public static void Save()
        {
            string json = JsonSerializer.Serialize(downloadedMods.Select(x => x.Value.infoMod).ToArray());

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
