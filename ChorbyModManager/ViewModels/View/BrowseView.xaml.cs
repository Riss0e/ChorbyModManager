using ChorbyModManager.Core;
using ChorbyModManager.Views.Model;
using System;
using System.Threading.Tasks;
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

        private void ScrollViewer_Loaded(object sender, EventArgs e)
        {
            ScrollViewer scroll = (ScrollViewer)sender;

            if (scroll.ExtentHeight <= scroll.ViewportHeight)
            {
                Fetcher.FetchInitial();
            }
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (cooldowned) return;

            ScrollViewer scroll = (ScrollViewer)sender;

            if (scroll.VerticalOffset + scroll.ViewportHeight > scroll.ExtentHeight - 180.0)
            {
                Fetcher.FetchInitial();
                Cooldown();
            }
        }

        private bool cooldowned;
        private async void Cooldown()
        {
            cooldowned = true;
            await Task.Delay(1000);
            cooldowned = false;
        }
    }
}
