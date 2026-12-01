using System.Windows.Media;

namespace ChorbyModManager.Core.Mods
{
    public class ModItem
    {
        public ModData dataMod { get; set; } = new ModData();
        public AuthorData dataAuthor { get; set; } = new AuthorData();
        public ImageSource dataIcon { get; set; }
        public string dataDescription { get; set; }
    }
}
