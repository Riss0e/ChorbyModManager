using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using ChorbyModManager.Views.Model;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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

        private static bool isLaunching;
        private void Button_Click(object sender, RoutedEventArgs e) // PLAY
        {
            ConfigHandler.Save();
            ModInfoHandler.Save();

            if (Helpers.pluginPath == null || !Directory.Exists(Helpers.pluginPath) || isLaunching) return;

            isLaunching = true;
            Logger.LogTime("Launching game!");
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.IsActive))
            {
                string id = item.id.ToString();

                string path = Path.Combine(Helpers.pluginPath, id);

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                File.Copy(Path.Combine(Helpers.cachePath, id, "mod.dll"), Path.Combine(path, "mod.dll"));
            }

            int i = 0;
            foreach (string local in Directory.GetDirectories(Helpers.localPath))
            {
                string dir = Path.Combine(Path.Combine(Helpers.pluginPath, $"0local_{i}"));
                Directory.CreateDirectory(dir);

                //if (local.EndsWith("_BEPINEX")) // temp contentloader code for loading bepinex mods. will be implemented for downloadable items too eventually without content loader (built-in)
                //{
                //    RecursivePath(local, dir);
                //}
                //else
                //{ did not work at all
                foreach (string mod in Directory.GetFiles(local, "*", SearchOption.AllDirectories))
                {
                    File.Copy(mod, Path.Combine(dir, Path.GetFileName(mod)));
                }
                //}

                i++;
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
                isLaunching = false;
            }
        }

        //private void RecursivePath(string source, string target)
        //{
        //    foreach (string item in Directory.GetFiles(source))
        //        File.Copy(item, Path.Combine(target, Path.GetFileName(item)));

        //    foreach (string item in Directory.GetDirectories(source))
        //    {
        //        string to = Path.Combine(target, Path.GetFileName(item));
        //        Directory.CreateDirectory(to);
        //        RecursivePath(item, to);
        //    }
        //}

        private static async Task GameExit()
        {
            Process game = null;

            for (int i = 0; i < 30 && game == null; i++)
            {
                await Task.Delay(1000);
                game = Process.GetProcessesByName("Content Warning").FirstOrDefault();

                if (game != null) break;
            }

            EnableAfterCooldown();

            if (game == null)
            {
                Logger.LogWarning("Game did not launch!");
                return;
            }

            await Task.Run(() => game.WaitForExit());

            Logger.LogTime("Game closed!");
            ResetPlugins();
        }

        private static async void EnableAfterCooldown()
        {
            await Task.Delay(10000);
            isLaunching = false;
        }

        public static void ResetPlugins()
        {
            if (Helpers.pluginPath == null || !Directory.Exists(Helpers.pluginPath) || Helpers.localPath == null || !Directory.Exists(Helpers.localPath)) return;

            foreach (string path in Directory.GetDirectories(Helpers.pluginPath))
            {
                string file = Path.GetFileName(path);

                if (!char.IsDigit(file[0]) && !char.IsDigit(file[path.Length - 1]))
                {
                    Directory.Move(path, Path.Combine(Helpers.localPath, file));
                }
            }

            Directory.Delete(Helpers.pluginPath, true);
            Directory.CreateDirectory(Helpers.pluginPath);
        }
    }
}
