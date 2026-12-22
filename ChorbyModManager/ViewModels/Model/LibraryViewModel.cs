using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using ChorbyModManager.Views.View;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ChorbyModManager.Views.Model
{
    public class LibraryViewModel : ObservableObject
    {
        public event Action UpdateMainProperties;

        public TextItem InfoText { get; set; }
        public ObservableCollection<ModItem> DisplayedModsLiked { get; set; } = new ObservableCollection<ModItem>();
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand ToggleCommand { get; set; }
        public RelayCommand InfoCommand { get; set; }
        public RelayCommand RemoveLikeCommand { get; set; }

        public int activeMods;

        ModItem lastInteractedInfo;

        public LibraryViewModel()
        {
            ModDisplayHandler.OnModReadyLibrary += OnModReady;
            OptionsView.RefreshUnfavorite += UpdateUnfavorite;

            InfoText = new TextItem();

            ToggleCommand = new RelayCommand(o => Toggle(o as ModItem));
            InfoCommand = new RelayCommand(o => Info(o as ModItem));
            RemoveLikeCommand = new RelayCommand(o => RemoveOrLike(o as ModItem));

            ModInfoHandler.Initializer();
        }

        private void UpdateUnfavorite()
        {
            foreach (ModItem favorite in DisplayedModsLiked)
            {
                DisplayedMods.Add(favorite);
            }
            DisplayedModsLiked.Clear();

            UpdateInfo();
        }

        private void OnModReady(ModItem item)
        {
            if (!item.infoMod.IsAdded)
            {
                DisplayedMods.Remove(item);
                DisplayedModsLiked.Remove(item);
                return;
            }

            if (item.infoMod.IsLiked)
            {
                DisplayedMods.Remove(item);
                DisplayedModsLiked.Add(item);
            }
            else
            {
                DisplayedModsLiked.Remove(item);
                DisplayedMods.Add(item);
            }

            UpdateInfo();
        }

        private void Toggle(ModItem item)
        {
            item.infoMod.IsActive = !item.infoMod.IsActive;
            item.Enabled = item.infoMod.IsActive;

            UpdateInfo();
        }

        private void UpdateInfo()
        {
            activeMods = DisplayedMods.Count(x => x.infoMod.IsActive) + DisplayedModsLiked.Count(x => x.infoMod.IsActive);

            InfoText.Contents = $"{activeMods}/{DisplayedMods.Count + DisplayedModsLiked.Count} Enabled";

            UpdateMainProperties?.Invoke();
        }

        private void Info(ModItem item)
        {
            if (lastInteractedInfo != null && lastInteractedInfo != item)
                lastInteractedInfo.Info = false;

            item.Info = !item.Info;

            if (item.Info)
                lastInteractedInfo = item;

            if (item.Description == "Loading...")
            {
                _ = Fetcher.instance?.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }
        }

        private void RemoveOrLike(ModItem item)
        {
            string id = item.id.ToString();

            if (item.Info)
            {
                item.infoMod.IsLiked = !item.infoMod.IsLiked;
                item.Favorite = item.infoMod.IsLiked;

                string pathC = Path.Combine(Helpers.cachePath, id, "about.txt");
                string pathT = Path.Combine(Helpers.tempPath, id, "about.txt");

                if (!File.Exists(pathT))
                {
                    _ = DelayAddDescription(item);
                }

                if (item.Favorite)
                {
                    DisplayedMods.Remove(item);
                    DisplayedModsLiked.Add(item);

                    File.Copy(pathT, pathC);
                }
                else
                {
                    DisplayedModsLiked.Remove(item);
                    DisplayedMods.Add(item);

                    if (File.Exists(pathC))
                    {
                        File.Delete(pathC);
                    }
                }

                if (!ModInfoHandler.downloadedMods.ContainsKey(item.id))
                    ModInfoHandler.downloadedMods.Add(item.id, item);

                ModDisplayHandler.RefreshMod(item, true);
            }
            else
            {
                item.infoMod.IsAdded = false;
                item.infoMod.IsActive = false;
                if (item.Favorite)
                    File.Delete(Path.Combine(Helpers.cachePath, id, "mod.dll"));
                else
                {
                    Directory.Delete(Path.Combine(Helpers.cachePath, id), true);
                    ModInfoHandler.downloadedMods.Remove(item.id);
                }
                item.State = ModState.None;

                ModDisplayHandler.TryRemoveModLibrary(item);
            }

            UpdateInfo();
        }

        private async Task DelayAddDescription(ModItem item)
        {
            await Fetcher.instance?.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));

            string id = item.id.ToString();

            if (item.infoMod.IsLiked)
                File.Copy(Path.Combine(Helpers.tempPath, id, "about.txt"), Path.Combine(Helpers.cachePath, id, "about.txt"));
            else
            {
                string cache = Path.Combine(Helpers.cachePath, id, "about.txt");
                if (File.Exists(cache))
                    File.Delete(cache);
            }    
        }
    }
}
