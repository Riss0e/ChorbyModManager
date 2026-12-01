using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System.Collections.ObjectModel;

namespace ChorbyModManager.Views.Model
{
    public class BrowseViewModel : ObservableObject
    {
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();

        public BrowseViewModel()
        {
            ModDisplayHandler.onModReady += OnModReady;

            Fetcher.Initialize();
            Fetcher.FetchInitial();
        }

        private void OnModReady(ModItem item)
        {
            DisplayedMods.Add(item);
        }
    }
}