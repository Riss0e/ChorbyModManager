using ChorbyModManager.Views.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ChorbyModManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void ClearFocus(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject obj && !(obj is TextBox))
            {
                Keyboard.ClearFocus();
            }
        }

        private void RadioButton_Checked_2(object sender, RoutedEventArgs e) // LIBRARY
        {
            MainViewModel.GoToLibrary.Execute();
        }

        private void RadioButton_Checked_3(object sender, RoutedEventArgs e) // BROWSE
        {
            MainViewModel.GoToBrowse.Execute();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e) // OPTIONS
        {
            MainViewModel.GoToOptions.Execute();
        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e) // ABOUT
        {
            MainViewModel.GoToAbout.Execute();
        }

        private void Button_Click(object sender, RoutedEventArgs e) // PLAY
        {

        }
    }
}
