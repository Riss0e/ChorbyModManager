using ChorbyModManager.Core;
using System.Windows;
using System.Windows.Controls;

namespace ChorbyModManager.Views.View
{
    /// <summary>
    /// Interaction logic for OptionsView.xaml
    /// </summary>
    public partial class OptionsView : UserControl
    {
        public OptionsView()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            string path = null; //ConfigHandler.FindGame(); null for testing
            if (path == null)
            {
                MessageBoxResult result = MessageBox.Show("Do you want to find it manually?", "Game path not found!", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    // wip
                    //var dialog = new Microsoft.Win32.SaveFileDialog(); // should return a folder path instead of saving this file!!!!!!!!!!!!!!
                    //dialog.FileName = "Document"; // Default file name
                    //dialog.DefaultExt = ".txt"; // Default file extension
                    //dialog.Filter = "Text documents (.txt)|*.txt"; // Filter files by extension

                    //// Show save file dialog box
                    //bool? result2 = dialog.ShowDialog();

                    //// Process save file dialog box results
                    //if (result2 == true)
                    //{
                    //    // Save document
                    //    string filename = dialog.FileName;
                    //}
                }
            }
        }
    }
}
