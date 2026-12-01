using ChorbyModManager.Core;
using ChorbyModManager.Views.Model;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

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
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            var scrollViewer = (ScrollViewer)sender;

            double threshold = 400; // pixels from bottom to trigger early
            if (scrollViewer.VerticalOffset + scrollViewer.ViewportHeight > scrollViewer.ExtentHeight - threshold)
            {
                Fetcher.FetchInitial();
            }
        }
    }
}
