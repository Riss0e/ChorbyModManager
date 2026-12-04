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
        public string dataDescription { get; set; }

        private bool enabled;
        public bool Enabled { get => enabled; set { enabled = value; OnPropertyChanged(); } }

        private ModState state;
        public ModState State { get => state; set { state = value; OnPropertyChanged(); } }

        private int progress;
        public int Progress { get => progress; set { progress = value; OnPropertyChanged(); } }
    }
}
