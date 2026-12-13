using ChorbyModManager.Core.Mods;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace ChorbyModManager.Core
{
    public static class CollectionHandler
    {
        public static void ExportAndSave(ModItem[] items, string[] locals)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Export Collection as...",
                Filter = "Chorby Mod Collection (*.cmc)|*.cmc",
                FileName = "New Chorby Mod Collection",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
            };

            if (dialog.ShowDialog() == true)
            {
                if (File.Exists(dialog.FileName))
                    File.Delete(dialog.FileName);

                using (ZipArchive file = ZipFile.Open(dialog.FileName, ZipArchiveMode.Create))
                {
                    string json = JsonSerializer.Serialize(items.Select(x => x.id).ToArray());

                    using (StreamWriter writer = new StreamWriter(file.CreateEntry("mods.json").Open()))
                    {
                        writer.Write(json);
                    }
                    
                    foreach (string item in locals)
                    {
                        RecursiveArchive(item, file);
                    }
                }
            }
        }

        public static void Import(string path, int type)
        {
            int[] getThese;

            using (ZipArchive archive = ZipFile.OpenRead(path))
            {
                // Online
                ZipArchiveEntry mods = archive.GetEntry("mods.json");
                if (mods != null)
                {
                    using (StreamReader reader = new StreamReader(mods.Open()))
                    {
                        getThese = JsonSerializer.Deserialize<int[]>(reader.ReadToEnd());
                    }

                    if (getThese?.Length > 0)
                    {
                        MessageBoxResult result = MessageBox.Show($"Download {getThese.Length} Mods?", "Importing...", MessageBoxButton.YesNo);

                        if (result == MessageBoxResult.Yes)
                        {
                            ActionAfterFetch(getThese, type);
                        }
                    }
                }

                // Local
                if (Helpers.localPath != null && Directory.Exists(Helpers.localPath))
                {
                    List<ZipArchiveEntry> localMods = new List<ZipArchiveEntry>();
                    foreach (ZipArchiveEntry item in archive.Entries)
                    {
                        if (item.FullName.StartsWith("local/") && !string.IsNullOrEmpty(item.Name))
                        {
                            localMods.Add(item);
                        }
                    }

                    if (localMods.Count > 0)
                    {
                        MessageBoxResult result = MessageBox.Show($"Add {localMods.Count} local Mods to Locals folder?", "Importing...", MessageBoxButton.YesNo);

                        if (result == MessageBoxResult.Yes)
                        {
                            bool? overwrite = null;
                            foreach (ZipArchiveEntry item in localMods)
                            {
                                string fullPath = Path.Combine(Helpers.localPath, item.FullName.Substring(6));
                                string dir = Path.GetDirectoryName(fullPath);
                                if (!Directory.Exists(dir))
                                    Directory.CreateDirectory(dir);

                                if (File.Exists(fullPath))
                                {
                                    if (overwrite == null)
                                    {
                                        MessageBoxResult result2 = MessageBox.Show($"Already existing file from import found in Locals! Enable overwriting?", "Importing...", MessageBoxButton.YesNo);
                                        overwrite = result2 == MessageBoxResult.Yes;
                                    }

                                    if (overwrite.HasValue)
                                        item.ExtractToFile(fullPath, overwrite.Value);
                                    else
                                        item.ExtractToFile(fullPath);
                                }
                            }
                        }
                    }
                }
            }
        }

        private static async void ActionAfterFetch(int[] ids, int action)
        {
            Logger.LogTime("Started downloading Collection...");
            await Fetcher.FetchArray(ids);

            if (action >= 2)
            {
                foreach (ModItem item in ModInfoHandler.downloadedMods.Values)
                {
                    item.infoMod.IsActive = false;
                    item.Enabled = false;
                }
            }

            foreach (int id in ids)
            {
                ModItem item;
                if (Fetcher.fetchedModData.ContainsKey(id))
                {
                    item = Fetcher.fetchedModData[id];
                }
                else
                {
                    item = new ModItem() { id = id, Enabled = action == 3, infoMod = new ModInfo() { IdInfo = id, IsAdded = true, IsActive = action == 3 } };
                    Fetcher.fetchedModData.Add(id, item);
                }

                item.infoMod.IsAdded = true;
                item.State = ModState.Installed;
                string text = id.ToString();
                if (item.infoMod.IsLiked)
                    File.Copy(Path.Combine(Helpers.tempPath, text, "mod.dll"), Path.Combine(Helpers.cachePath, text, "mod.dll"));
                else
                    Helpers.CopyMod(Path.Combine(Helpers.tempPath, text), Path.Combine(Helpers.cachePath, text));

                if (!ModInfoHandler.downloadedMods.ContainsKey(id))
                    ModInfoHandler.downloadedMods.Add(id, item);

                Fetcher.LoadData(item, Fetcher.FetchType.Data, Fetcher.FetchType.Icon);

                ModDisplayHandler.TryDisplayModLibrary(ModInfoHandler.downloadedMods[id]);
            }

            Logger.LogTime("Finished downloading Collection!");
        }

        private static void RecursiveArchive(string source, ZipArchive target)
        {
            DirectoryInfo targetPath = Directory.GetParent(source);
            Stack<string> pathParts = new Stack<string>();
            pathParts.Push(Path.GetFileName(source));
            while (targetPath != null && targetPath.FullName != Helpers.localPath)
            {
                pathParts.Push(targetPath.Name);
                targetPath = targetPath.Parent;
            }

            if (targetPath == null)
            {
                Logger.LogError($"Error getting local mod {source}! Skipped");
                return;
            }

            string archivePath = Path.Combine(pathParts.ToArray());
            archivePath = Path.Combine("local", archivePath);

            foreach (string item in Directory.GetFiles(source))
                target.CreateEntryFromFile(item, Path.Combine(archivePath, Path.GetFileName(item)));

            foreach (string item in Directory.GetDirectories(source))
                RecursiveArchive(item, target);

        }
    }
}
