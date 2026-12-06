using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System.Collections.ObjectModel;

namespace ChorbyModManager.Views.Model
{
    public class LibraryViewModel : ObservableObject
    {
        public ObservableCollection<ModItem> DisplayedMods { get; set; } = new ObservableCollection<ModItem>();
        public RelayCommand ToggleCommand { get; set; }

        public LibraryViewModel()
        {
            ModDisplayHandler.onModReadyLibrary += OnModReady;
            ToggleCommand = new RelayCommand(o => Toggle(o as ModItem));

            ModInfoHandler.Initializer();
        }

        private void OnModReady(ModItem item)
        {
            DisplayedMods.Add(item);
        }

        private void Toggle(ModItem item)
        {
            item.infoMod.isActive = !item.infoMod.isActive;
            item.Enabled = item.infoMod.isActive;
            // does not get moved here. when play gets pressed, it makes the Plugins folder, copies all active mods there and then launches the game
            // then it deletes the Plugins folder in these moments:
            // - if the game is closed
            // - if the manager is closed and the game is closed (just in case)
            // - if the manager is opened and the game is closed
            // Helpers has a nice function for this
        }
    }
}
