using ChorbyModManager.Core;
using System;
using System.Windows.Controls;

namespace ChorbyModManager.Views.View
{
    /// <summary>
    /// Interaction logic for LibraryView.xaml
    /// </summary>
    public partial class LibraryView : UserControl
    {
        public LibraryView()
        {
            InitializeComponent();
        }

        private void ScrollViewer_Loaded(object sender, EventArgs e)
        {
            ScrollViewer scroll = (ScrollViewer)sender;

            if (scroll.ExtentHeight <= scroll.ViewportHeight)
            {
                Fetcher.FetchInitial();
            }
        }
    }
}