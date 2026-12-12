using ChorbyModManager.Core;
using System;
using System.Threading.Tasks;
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
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }

        private void ScrollViewer_Loaded(object sender, EventArgs e)
        {
            CooldownThenCheck(sender as ScrollViewer);
        }

        private void ScrollViewer_Scroll(object sender, ScrollChangedEventArgs e)
        {
            if (cooldowned) return;

            cooldowned = true;
            CooldownThenCheck(sender as ScrollViewer);
        }

        private bool cooldowned;
        private async void CooldownThenCheck(ScrollViewer scroller)
        {
            while (scroller.VerticalOffset + scroller.ViewportHeight > scroller.ExtentHeight / 1.5f)
            {
                Fetcher.FetchInitial();
                await Task.Delay(1000);
            }
            cooldowned = false;
        }
    }
}
