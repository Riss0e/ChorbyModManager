using System.Windows.Media;

namespace ChorbyModManager.Core.Mods
{
    public enum ModState { None, Loading, Installed }

    public class ModItem : ObservableObject
    {
        public int id { get; set; } = -1;

        public ModData dataMod { get; set; } = new ModData();
        public ModInfo infoMod { get; set; } = new ModInfo();
        public AuthorData dataAuthor { get; set; } = new AuthorData();

        public ImageSource dataIcon { get; set; }

        private string description = "Loading...";
        public string Description { get => description; set { description = value; OnPropertyChanged(); } }

        private bool favorite;
        public bool Favorite { get => favorite; set { favorite = value; OnPropertyChanged(); } }

        private bool secret;
        public bool Secret { get => secret; set { secret = value; OnPropertyChanged(); } }

        private bool info;
        public bool Info { get => info; set { info = value; OnPropertyChanged(); } }

        private bool enabled;
        public bool Enabled { get => enabled; set { enabled = value; OnPropertyChanged(); } }

        private ModState state;
        public ModState State { get => state; set { state = value; OnPropertyChanged(); } }

        private int progress;
        public int Progress { get => progress; set { progress = value; OnPropertyChanged(); } }

        internal void PageSwitched()
        {
            Info = false;
        }
    }
}
