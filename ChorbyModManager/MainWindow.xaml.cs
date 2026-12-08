using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using ChorbyModManager.Views.Model;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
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
            if (Helpers.pluginPath == null || !Directory.Exists(Helpers.pluginPath)) return;

            Logger.LogTime("Launching game!");
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.isActive))
            {
                string id = item.id.ToString();

                string path = Path.Combine(Helpers.pluginPath, id);

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                File.Copy(Path.Combine(Helpers.cachePath, id, "mod.dll"), Path.Combine(path, "mod.dll"));
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = $"steam://rungameid/2881650",
                    UseShellExecute = true
                });

                _ = GameExit();

            }
            catch (Exception er)
            {
                Logger.LogError($"Game failed to launch: {er}");
            }
        }

        private static async Task GameExit()
        {
            Process game = null;

            for (int i = 0; i < 30 && game == null; i++)
            {
                await Task.Delay(1000);
                game = Process.GetProcessesByName("Content Warning").FirstOrDefault();

                if (game != null) break;
            }

            if (game == null)
            {
                Logger.LogWarning("Game did not launch!");
                return;
            }

            await Task.Run(() => game.WaitForExit());

            Logger.LogTime("Game closed!");
            ResetPlugins();
        }

        public static void ResetPlugins()
        {
            if (Helpers.pluginPath == null || !Directory.Exists(Helpers.pluginPath)) return;

            Directory.Delete(Helpers.pluginPath, true);
            Directory.CreateDirectory(Helpers.pluginPath);
        }
    }
}
