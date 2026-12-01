using System.Windows.Media;

namespace ChorbyModManager.Core.Mods
{
    public enum DownloadState { Ready, Loading, Done }

    public class ModItem : ObservableObject
    {
        public ModData dataMod { get; set; } = new ModData();
        public AuthorData dataAuthor { get; set; } = new AuthorData();

        public ImageSource dataIcon { get; set; }
        public string dataDescription { get; set; }

        private DownloadState state;
        public DownloadState State { get => state; set { state = State; OnPropertyChanged(); } }
    }
}
