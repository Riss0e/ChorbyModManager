using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;

namespace ChorbyModManager.Views.Model
{
    public class MainViewModel : ObservableObject
    {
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
            ModInfoHandler.Initializer();
            Helpers.InitializeModSearch();

            libraryVM = new LibraryViewModel();
            browseVM = new BrowseViewModel();
            optionsVM = new OptionsViewModel();
            aboutVM = new AboutViewModel();

            GoToLibrary = new RelayCommand(o => { CurrentView = libraryVM; });
            GoToBrowse = new RelayCommand(o => { CurrentView = browseVM; });
            GoToOptions = new RelayCommand(o => { CurrentView = optionsVM; });
            GoToAbout = new RelayCommand(o => { CurrentView = aboutVM; });

            CurrentView = libraryVM;
        }
    }
}
