using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System.Collections.ObjectModel;
using System.IO;

namespace ChorbyModManager.Views.Model
{
    public class LibraryViewModel : ObservableObject
    {
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand ToggleCommand { get; set; }
        public RelayCommand RemoveCommand { get; set; }

        public LibraryViewModel()
        {
            ModDisplayHandler.onModReadyLibrary += OnModReady;
            ToggleCommand = new RelayCommand(o => Toggle(o as ModItem));
            RemoveCommand = new RelayCommand(o => Remove(o as ModItem));

            ModInfoHandler.Initializer();
        }

        private void OnModReady(ModItem item)
        {
            if (item.infoMod.isAdded)
                DisplayedMods.Add(item);
            else
                DisplayedMods.Remove(item);
        }

        private void Toggle(ModItem item)
        {
            item.infoMod.isActive = !item.infoMod.isActive;
            item.Enabled = item.infoMod.isActive;
        }

        private void Remove(ModItem item)
        {
            if (!item.infoMod.isAdded) return;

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
