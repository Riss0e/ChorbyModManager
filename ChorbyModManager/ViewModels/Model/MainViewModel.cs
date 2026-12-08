using ChorbyModManager.Core;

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

            GoToLibrary = new RelayCommand(o => { CurrentView = libraryVM; });
            GoToBrowse = new RelayCommand(o => { CurrentView = browseVM; });
            GoToOptions = new RelayCommand(o => { CurrentView = optionsVM; });
            GoToAbout = new RelayCommand(o => { CurrentView = aboutVM; });

            CurrentView = libraryVM;
        }

        private void UpdatePlayButton()
        {
            ModsActive = $"Start Game\n{libraryVM.activeMods} Mods";
            OnPropertyChanged(nameof(ModsActive));
        }
    }
}
