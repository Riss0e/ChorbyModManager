using ChorbyModManager.Core;
using System.Windows.Controls;

namespace ChorbyModManager.Views.View
{
    /// <summary>
    /// Interaction logic for BrowseView.xaml
    /// </summary>
    public partial class BrowseView : UserControl
    {
        public BrowseView()
        {
            InitializeComponent();
            Fetcher.Initialize();
            Fetcher.FetchInitial();
        }
    }
}
