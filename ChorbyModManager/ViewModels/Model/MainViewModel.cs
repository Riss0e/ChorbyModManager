using ChorbyModManager.Core;
using System;

namespace ChorbyModManager.Views.Model
{
    public class MainViewModel : ObservableObject
    {
        public string ModsActive { get; set; } = "Start Game\n0 Mods";

        public static RelayCommand GoToLibrary { get; set; }
        public static RelayCommand GoToBrowse { get; set; }
        public static RelayCommand GoToOptions { get; set; }
        public static RelayCommand GoToAbout { get; set; }

        public static LibraryViewModel libraryVM;
        public static BrowseViewModel browseVM;
        public static OptionsViewModel optionsVM;
        public static AboutViewModel aboutVM;

        public static event Action OnPageSwitch;

        private object _currentView;
        
        public object CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            Helpers.InitializeModSearch();

            libraryVM = new LibraryViewModel();
            browseVM = new BrowseViewModel();
            optionsVM = new OptionsViewModel();
            aboutVM = new AboutViewModel();

            libraryVM.UpdateMainProperties += UpdatePlayButton;
            UpdatePlayButton();

            GoToLibrary = new RelayCommand(o => { if (CurrentView != libraryVM) { CurrentView = libraryVM; OnPageSwitch?.Invoke(); } });
            GoToBrowse = new RelayCommand(o => { if (CurrentView != browseVM) { CurrentView = browseVM; OnPageSwitch?.Invoke(); } });
            GoToOptions = new RelayCommand(o => { if (CurrentView != optionsVM) { CurrentView = optionsVM; OnPageSwitch?.Invoke(); } });
            GoToAbout = new RelayCommand(o => { if (CurrentView != aboutVM) { CurrentView = aboutVM; OnPageSwitch?.Invoke(); } });

            CurrentView = libraryVM;
        }

        private void UpdatePlayButton()
        {
            ModsActive = $"Start Game\n{libraryVM.activeMods} Mods";
            OnPropertyChanged(nameof(ModsActive));
        }
    }
}
