using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;

namespace ChorbyModManager.Views.View
{
    /// <summary>
    /// Interaction logic for BrowseView.xaml
    /// </summary>
    public partial class BrowseView : UserControl
    {
        internal static UniformGrid display;

        public BrowseView()
        {
            InitializeComponent();
            Fetcher.Initialize();
            Fetcher.FetchInitial();

            display = (FindName("Display") as UniformGrid);
        }
    }
}
