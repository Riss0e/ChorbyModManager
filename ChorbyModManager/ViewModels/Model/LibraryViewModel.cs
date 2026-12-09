using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;

namespace ChorbyModManager.Views.Model
{
    public class LibraryViewModel : ObservableObject
    {
        public TextItem InfoText { get; set; }
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand ToggleCommand { get; set; }
        public RelayCommand InfoCommand { get; set; }
        public RelayCommand RemoveCommand { get; set; } // likes if info menu is open

        public int activeMods;
        public event Action UpdateMainProperties;

        ModItem lastInteractedInfo;

        public LibraryViewModel()
        {
            InfoText = new TextItem();

            ModDisplayHandler.onModReadyLibrary += OnModReady;
            ToggleCommand = new RelayCommand(o => Toggle(o as ModItem));
            InfoCommand = new RelayCommand(async o => await Info(o as ModItem));
            RemoveCommand = new RelayCommand(o => RemoveOrLike(o as ModItem));

            ModInfoHandler.Initializer();
        }

        private void OnModReady(ModItem item)
        {
            if (item.infoMod.isAdded)
                DisplayedMods.Add(item);
            else
                DisplayedMods.Remove(item);

            UpdateInfo();
        }

        private void Toggle(ModItem item)
        {
            item.infoMod.isActive = !item.infoMod.isActive;
            item.Enabled = item.infoMod.isActive;

            UpdateInfo();
        }

        private void UpdateInfo()
        {
            activeMods = DisplayedMods.Count(x => x.infoMod.isActive);

            InfoText.Contents = $"{activeMods}/{DisplayedMods.Count} Enabled";

            UpdateMainProperties?.Invoke();
        }

        private async Task Info(ModItem item)
        {
            if (lastInteractedInfo != item && lastInteractedInfo != null)
                lastInteractedInfo.Info = false;

            item.Info = !item.Info;

            if (item.Description == "Loading...")
            {
                await Fetcher.instance.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }

            if (item.Info)
                lastInteractedInfo = item;
        }

        private void RemoveOrLike(ModItem item)
        {
            if (!item.infoMod.isAdded) return;

            if (item.Info)
            {
                string pTo = Path.Combine(Helpers.tempPath, item.id.ToString(), "about.txt");
                string pFrom = Path.Combine(Helpers.cachePath, item.id.ToString(), "about.txt");

                item.Favorite = item.infoMod.isLiked;
                item.infoMod.isLiked = !item.infoMod.isLiked;

                if (item.Favorite && File.Exists(pTo))
                    File.Copy(pTo, pFrom);
                else if (!item.Favorite && File.Exists(pFrom))
                    File.Delete(pFrom);
            }
            else
            {
                Directory.Delete(Path.Combine(Helpers.cachePath, item.id.ToString()), true);
                item.infoMod.isAdded = false;
                item.infoMod.isActive = false;
                if (!item.infoMod.isLiked && ModInfoHandler.downloadedMods.ContainsKey(item.id))
                    ModInfoHandler.downloadedMods.Remove(item.id);
                item.State = ModState.None;

                ModDisplayHandler.TryRemoveModLibrary(item);
            }
        }
    }
}
