using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ChorbyModManager.Views.Model
{
    public class BrowseViewModel : ObservableObject
    {
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand DownloadCommand { get; set; }

        public BrowseViewModel()
        {
            ModDisplayHandler.onModReady += OnModReady;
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
            if (item.State == DownloadState.Loading) return;

            Logger.LogTime($"Started downloading {item.dataMod.title}");
            item.State = DownloadState.Loading;
            await Fetcher.instance.FetcherMod(new Fetcher.Request(item.dataMod.modID, Fetcher.FetchType.Mod));
            item.State = DownloadState.Done;
            Logger.LogTime($"Finished downloading {item.dataMod.title}");
        }
    }
}