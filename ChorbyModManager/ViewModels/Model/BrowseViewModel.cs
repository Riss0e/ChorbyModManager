using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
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
            InfoText = new TextItem();

            ModDisplayHandler.onModReadyBrowse += OnModReady;
            DownloadCommand = new RelayCommand(async o => await Download(o as ModItem));
            InfoCommand = new RelayCommand(o => Info(o as ModItem));
            FavoriteCommand = new RelayCommand(async o => await Favorite(o as ModItem));

            Fetcher.Initialize();
            Fetcher.FetchInitial();
        }

        private void OnModReady(ModItem item)
        {
            if (item.infoMod.isLiked)
            {
                DisplayedMods.Remove(item);
                DisplayedModsLiked.Add(item);
            }
            else
            {
                DisplayedModsLiked.Remove(item);
                DisplayedMods.Add(item);
            }

            InfoText.Contents = $"{DisplayedMods.Count + DisplayedModsLiked.Count} Results";
        }

        private async Task Download(ModItem item)
        {
            if (item.infoMod.isAdded) return;

            Logger.LogTime($"Started downloading {item.dataMod.title}");
            item.State = ModState.Loading;
            await Fetcher.instance.FetcherMod(new Fetcher.Request(item, true, Fetcher.FetchType.Mod));
            item.infoMod.isAdded = true;
            if (!ModInfoHandler.downloadedMods.ContainsKey(item.id))
                ModInfoHandler.downloadedMods.Add(item.id, item);
            item.State = ModState.Installed;
            Logger.LogTime($"Finished downloading {item.dataMod.title}");
            Helpers.CopyMod(item, Path.Combine(Helpers.tempPath, item.id.ToString()), Path.Combine(Helpers.cachePath, item.id.ToString()));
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
                _ = Fetcher.instance.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }
        }

        private async Task Favorite(ModItem item)
        {
            Helpers.CopyMod(item, Path.Combine(Helpers.tempPath, item.id.ToString()), Path.Combine(Helpers.cachePath, item.id.ToString()));

            item.infoMod.isLiked = !item.infoMod.isLiked;
            item.Favorite = item.infoMod.isLiked;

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

            ModDisplayHandler.RefreshMod(item, false);

            string pathFrom = Path.Combine(Helpers.tempPath, item.id.ToString(), "about.txt");
            string pathTo = Path.Combine(Helpers.cachePath, item.id.ToString(), "about.txt");

            if (!File.Exists(pathFrom))
            {
                await Fetcher.instance.FetcherMod(new Fetcher.Request(item, false, Fetcher.FetchType.About));
            }

            if (item.Favorite)
                File.Copy(pathFrom, pathTo);
            else if (!item.Favorite && File.Exists(pathTo))
                File.Delete(pathTo);
        }
    }
}