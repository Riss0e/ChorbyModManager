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
                ModInfo[] check = null;
                try
                {
                    check = JsonSerializer.Deserialize<ModInfo[]>(data);
                }
                catch { }
                if (check != null)
                {
                    foreach (ModInfo info in check)
                    {
                        ModItem item;
                        if (Fetcher.fetchedModData.ContainsKey(info.IdInfo))
                        {
                            item = Fetcher.fetchedModData[info.IdInfo];
                            item.infoMod = info;
                        }
                        else
                        {
                            item = new ModItem() { id = info.IdInfo, infoMod = info };
                            Fetcher.fetchedModData.Add(item.id, item);
                        }

                        try
                        {
                            string path = Path.Combine(Helpers.cachePath, item.id.ToString());

                            if (info.IsAdded || info.IsLiked)
                            {
                                item.dataMod = JsonSerializer.Deserialize<ModData>(File.ReadAllText(Path.Combine(path, "data.json")));
                                item.dataIcon = Fetcher.LoadIcon(Path.Combine(path, "icon.png"));

                                string desc = Path.Combine(path, "about.txt");
                                if (File.Exists(desc))
                                    item.Description = File.ReadAllText(desc);

                                downloadedMods.Add(item.id, item);
                            }

                            Helpers.CopyMod(item, Path.Combine(Helpers.cachePath, item.id.ToString()), Path.Combine(Helpers.tempPath, item.id.ToString()), item.infoMod.IsLiked);

                            ModDisplayHandler.TryDisplayModLibrary(item);
                        }
                        catch
                        {
                            Logger.LogError($"Mod id not found in cache! Removing {item.id} from ModInfo..");
                        }
                    }

                    HashSet<string> modIds = downloadedMods.Keys.Select(x => x.ToString()).ToHashSet();
                    foreach (string recheck in Directory.GetDirectories(Helpers.cachePath))
                    {
                        string id = Path.GetFileName(recheck);
                        if (!modIds.Contains(id))
                        {
                            Logger.LogWarning($"Stale mod with id {id} in cache! deleting..");
                            try
                            {
                                Directory.Delete(recheck, true);
                            }
                            catch (Exception e)
                            {
                                Logger.LogError($"Stale mod deletion failed! {e}");

                            }
                        }
                    }
                }
                else
                {
                    File.WriteAllText(Helpers.modsFile, "[]");
                }

                if (check == null || downloadedMods.Count < check.Length)
                {
                    Save();
                }
            }
            else
            {
                File.WriteAllText(Helpers.modsFile, "[]");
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
        public int IdInfo { get; set; }
        public bool IsAdded { get; set; }
        public bool IsLiked { get; set; }
        public bool IsActive { get; set; }
    }
}
