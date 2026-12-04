using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace ChorbyModManager.Views.Model
{
    public class BrowseViewModel : ObservableObject
    {
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand DownloadCommand { get; set; }

        public BrowseViewModel()
        {
            ModDisplayHandler.onModReadyBrowse += OnModReady;
            DownloadCommand = new RelayCommand(async o => await Download(o as ModItem));

            Fetcher.Initialize();
            Fetcher.FetchInitial();
        }

        private void OnModReady(ModItem item)
        {
            DisplayedMods.Add(item);
        }

        private async Task Download(ModItem item)
        {
            if (item.State != ModState.None) return;

            Logger.LogTime($"Started downloading {item.dataMod.title}");
            item.State = ModState.Loading;
            await Fetcher.instance.FetcherMod(new Fetcher.Request(item, true, Fetcher.FetchType.Mod));
            item.infoMod.isAdded = true;
            if (!ModInfoHandler.downloadedMods.ContainsKey(item.id))
                ModInfoHandler.downloadedMods.Add(item.id, item);
            item.State = ModState.Installed;
            Logger.LogTime($"Finished downloading {item.dataMod.title}");
            Helpers.CopyMod(item, Path.Combine(Helpers.tempPath, item.id.ToString()), Path.Combine(Helpers.cachePath, item.id.ToString()), false);
            ModDisplayHandler.TryDisplayModLibrary(item);
        }
    }
}