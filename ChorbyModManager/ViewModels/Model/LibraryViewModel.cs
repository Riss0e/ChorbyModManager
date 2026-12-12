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
        public TextItem InfoText { get; set; }
        public ObservableCollection<ModItem> DisplayedModsLiked { get; set; } = new ObservableCollection<ModItem>();
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand ToggleCommand { get; set; }
        public RelayCommand InfoCommand { get; set; }
        public RelayCommand RemoveLikeCommand { get; set; }

        public int activeMods;
        public event Action UpdateMainProperties;

        ModItem lastInteractedInfo;

        public LibraryViewModel()
        {
            InfoText = new TextItem();

            ModDisplayHandler.OnModReadyLibrary += OnModReady;
            OptionsView.RefreshLibrary += UpdateUnfavorite;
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
                _ = Fetcher.instance.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }
        }

        private void RemoveOrLike(ModItem item)
        {
            if (item.Info)
            {
                item.infoMod.IsLiked = !item.infoMod.IsLiked;
                item.Favorite = item.infoMod.IsLiked;

                if (item.Favorite)
                {
                    DisplayedMods.Remove(item);
                    DisplayedModsLiked.Add(item);
                }
                else
                {
                    DisplayedModsLiked.Remove(item);
                    DisplayedMods.Add(item);
                }

                string pathFrom = Path.Combine(Helpers.tempPath, item.id.ToString(), "about.txt");

                if (File.Exists(pathFrom))
                {
                    AddDescription(item, pathFrom);
                }
                else
                {
                    _ = DelayAddDescription(item, pathFrom);
                }

                ModDisplayHandler.RefreshMod(item, true);
            }
            else
            {
                item.infoMod.IsAdded = false;
                item.infoMod.IsActive = false;
                if (item.Favorite)
                    File.Delete(Path.Combine(Helpers.cachePath, item.id.ToString(), "mod.dll"));
                else
                    Directory.Delete(Path.Combine(Helpers.cachePath, item.id.ToString()), true);
                ModInfoHandler.downloadedMods.Remove(item.id);
                item.State = ModState.None;

                ModDisplayHandler.TryRemoveModLibrary(item);
            }
        }

        private async Task DelayAddDescription(ModItem item, string source)
        {
            await Fetcher.instance.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));

            AddDescription(item, source);
        }

        private void AddDescription(ModItem item, string source)
        {
            string pathTo = Path.Combine(Helpers.cachePath, item.id.ToString(), "about.txt");

            if (item.Favorite && File.Exists(source))
                File.Copy(source, pathTo);
            else if (!item.Favorite && File.Exists(pathTo))
                File.Delete(pathTo);
        }
    }
}
