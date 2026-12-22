using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using ChorbyModManager.Views.View;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace ChorbyModManager.Views.Model
{
    public class BrowseViewModel : ObservableObject
    {
        public TextItem InfoText { get; set; }
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public ObservableCollection<ModItem> DisplayedModsLiked { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand DownloadCommand { get; set; }
        public RelayCommand InfoCommand { get; set; }
        public RelayCommand FavoriteCommand { get; set; }

        ModItem lastInteractedInfo;

        public BrowseViewModel()
        {
            ModDisplayHandler.OnModReadyBrowse += OnModReady;
            OptionsView.RefreshUnfavorite += UpdateUnfavorite;

            InfoText = new TextItem();

            DownloadCommand = new RelayCommand(async o => await Download(o as ModItem));
            InfoCommand = new RelayCommand(o => Info(o as ModItem));
            FavoriteCommand = new RelayCommand(async o => await Favorite(o as ModItem));

            Fetcher.Initialize();
            Fetcher.FetchInitial();
        }

        private void UpdateUnfavorite()
        {
            foreach (ModItem favorite in DisplayedModsLiked)
            {
                DisplayedMods.Add(favorite);
            }
            DisplayedModsLiked.Clear();
        }

        private void OnModReady(ModItem item)
        {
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

            InfoText.Contents = $"{Fetcher.fetchedModData.Count} Results";
        }

        private async Task Download(ModItem item)
        {
            if (item.infoMod.IsAdded) return;

            string id = item.id.ToString();

            Logger.LogTime($"Started downloading {item.dataMod.title}");
            item.State = ModState.Loading;
            await Fetcher.instance?.FetcherMod(new Fetcher.Request(item, true, Fetcher.FetchType.Mod));
            item.infoMod.IsAdded = true;
            if (!ModInfoHandler.downloadedMods.ContainsKey(item.id))
                ModInfoHandler.downloadedMods.Add(item.id, item);
            item.State = ModState.Installed;
            Logger.LogTime($"Finished downloading {item.dataMod.title}");
            if (item.infoMod.IsLiked)
                File.Copy(Path.Combine(Helpers.tempPath, id, "mod.dll"), Path.Combine(Helpers.cachePath, id, "mod.dll"));
            else
                Helpers.CopyMod(Path.Combine(Helpers.tempPath, id), Path.Combine(Helpers.cachePath, id));
            ModDisplayHandler.TryDisplayModLibrary(item);
        }

        private void Info(ModItem item)
        {
            if (lastInteractedInfo != item && lastInteractedInfo != null)
                lastInteractedInfo.Info = false;

            item.Info = !item.Info;

            if (item.Info)
                lastInteractedInfo = item;

            if (item.Description == "Loading...")
            {
                _ = Fetcher.instance?.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }
        }

        private async Task Favorite(ModItem item)
        {
            Helpers.CopyMod(Path.Combine(Helpers.tempPath, item.id.ToString()), Path.Combine(Helpers.cachePath, item.id.ToString()));

            item.infoMod.IsLiked = !item.infoMod.IsLiked;
            item.Favorite = item.infoMod.IsLiked;

            if (item.Favorite)
            {
                DisplayedMods.Remove(item);
                DisplayedModsLiked.Add(item);

                if (!ModInfoHandler.downloadedMods.ContainsKey(item.id))
                    ModInfoHandler.downloadedMods.Add(item.id, item);
            }
            else
            {
                DisplayedModsLiked.Remove(item);
                DisplayedMods.Add(item);

                if (!item.infoMod.IsAdded)
                    ModInfoHandler.downloadedMods.Remove(item.id);
            }

            ModDisplayHandler.RefreshMod(item, false);

            string pathFrom = Path.Combine(Helpers.tempPath, item.id.ToString(), "about.txt");
            string pathTo = Path.Combine(Helpers.cachePath, item.id.ToString(), "about.txt");

            if (!File.Exists(pathFrom))
            {
                await Fetcher.instance?.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }

            if (item.Favorite)
                File.Copy(pathFrom, pathTo);
            else if (!item.Favorite && File.Exists(pathTo))
                File.Delete(pathTo);
        }
    }
}