using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using ChorbyModManager.Views.Model;
using Ookii.Dialogs.Wpf;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ChorbyModManager.Views.View
{
    /// <summary>
    /// Interaction logic for OptionsView.xaml
    /// </summary>
    public partial class OptionsView : UserControl
    {
        public static event Action RefreshLibrary;

        public OptionsView()
        {
            InitializeComponent();

            if (ConfigHandler.config != null)
            {
                GamePathText.Text = ConfigHandler.config.GamePath;
                LogButton.IsChecked = ConfigHandler.config.EnableDebugLogging;
            }

            GamePathText.LostFocus += UpdateConfig;
        }

        public void UpdateConfig(object sender, RoutedEventArgs e)
        {
            if (GamePathText.Text != ConfigHandler.config.GamePath && Directory.Exists(GamePathText.Text) && File.Exists(Path.Combine(GamePathText.Text, "Content Warning.exe")))
            {
                ConfigHandler.config.GamePath = GamePathText.Text;
                ConfigHandler.Save();

                Helpers.pluginPath = Path.Combine(ConfigHandler.config.GamePath, "Plugins");
                Helpers.localPath = Path.Combine(ConfigHandler.config.GamePath, "Locals");

                if (!Directory.Exists(Helpers.localPath))
                    Directory.CreateDirectory(Helpers.localPath);

                if (Directory.Exists(Helpers.pluginPath))
                {
                    MainWindow.ResetPlugins();
                }
                else Directory.CreateDirectory(Helpers.pluginPath);

                MessageBox.Show("Successfully set game path!", "Set game path!");
            }
            else
            {
                MessageBoxResult result = MessageBox.Show("The game was not found in the path!\nAre you sure you want to set it?", "Game path not found!", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    ConfigHandler.config.GamePath = GamePathText.Text;
                    ConfigHandler.Save();
                }
                else
                {
                    GamePathText.Text = ConfigHandler.config.GamePath;
                }
            }
        }

        private void Button_1(object sender, RoutedEventArgs e)
        {
            string path = ConfigHandler.FindGame();
            if (path == null)
            {
                MessageBoxResult result = MessageBox.Show("Do you want to find it manually?", "Game path not found!", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    VistaFolderBrowserDialog dialog = new VistaFolderBrowserDialog
                    {
                        Description = "Select Content Warning .exe folder",
                        UseDescriptionForTitle = true
                    };

                    bool? result2 = dialog.ShowDialog();

                    if (result2.HasValue && result2.Value)
                    {
                        path = dialog.SelectedPath;
                    }
                }
            }

            if (path != null && File.Exists(Path.Combine(path, "Content Warning.exe")))
            {
                ConfigHandler.config.GamePath = path;
                ConfigHandler.Save();

                GamePathText.Text = path;

                MessageBox.Show("Successfully set game path!", "Set game path!");
            }
            else
            {
                MessageBox.Show("Failed to set game path!", "Game path not found!");
            }
        }

        private void Button_2(object sender, RoutedEventArgs e)
        {
            if (ConfigHandler.config.GamePath != null && Directory.Exists(ConfigHandler.config.GamePath))
            {
                Process.Start("explorer.exe", ConfigHandler.config.GamePath);
            }
            else
            {
                MessageBox.Show("Game path does not exist!", "Game path not found!");
            }
        }

        private void Button_App(object sender, RoutedEventArgs e)
        {
            Process.Start("explorer.exe", AppDomain.CurrentDomain.BaseDirectory);
        }

        private void Button_Plugins(object sender, RoutedEventArgs e)
        {
            if (Helpers.pluginPath != null && Directory.Exists(Helpers.pluginPath))
            {
                Process.Start("explorer.exe", Helpers.pluginPath);
            }
            else
            {
                MessageBox.Show("Plugins folder does not exist!", "Folder not found!");
            }
        }

        private void Button_Locals(object sender, RoutedEventArgs e)
        {
            if (Helpers.localPath != null && Directory.Exists(Helpers.localPath))
            {
                Process.Start("explorer.exe", Helpers.localPath);
            }
            else
            {
                MessageBox.Show("Locals folder does not exist!", "Folder not found!");
            }
        }

        private void Button_Enable(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values)
            {
                item.infoMod.IsActive = true;
                item.Enabled = true;
            }

            RefreshLibrary?.Invoke();
        }

        private void Button_Disable(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values)
            {
                item.infoMod.IsActive = false;
                item.Enabled = false;
            }

            RefreshLibrary?.Invoke();
        }

        private void Button_Unfavorite(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values)
            {
                if (item.infoMod.IsLiked)
                {
                    item.infoMod.IsLiked = false;
                    item.Favorite = false;

                    string path = Path.Combine(Helpers.cachePath, item.id.ToString(), "about.txt");

                    if (File.Exists(path))
                        File.Delete(path);
                }
            }

            RefreshLibrary?.Invoke();
        }

        private void Button_DeleteDisabled(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values.ToArray())
            {
                if (!item.infoMod.IsActive)
                {
                    item.infoMod.IsAdded = false;
                    item.infoMod.IsActive = false;
                    if (item.Favorite)
                        File.Delete(Path.Combine(Helpers.cachePath, item.id.ToString(), "mod.dll"));
                    else
                        Directory.Delete(Path.Combine(Helpers.cachePath, item.id.ToString()), true);
                    ModInfoHandler.downloadedMods.Remove(item.id);
                    item.State = ModState.None;

                    ModDisplayHandler.TryRemoveModLibrary(item);
                }
            }

            RefreshLibrary?.Invoke();
        }

        private void Button_Delete(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values.ToArray())
            {
                item.infoMod.IsAdded = false;
                item.infoMod.IsActive = false;
                if (item.Favorite)
                    File.Delete(Path.Combine(Helpers.cachePath, item.id.ToString(), "mod.dll"));
                else
                    Directory.Delete(Path.Combine(Helpers.cachePath, item.id.ToString()), true);
                ModInfoHandler.downloadedMods.Remove(item.id);
                item.State = ModState.None;

                ModDisplayHandler.TryRemoveModLibrary(item);
            }

            RefreshLibrary?.Invoke();
        }

        private void Toggle_Logging(object sender, RoutedEventArgs e)
        {
            if (ConfigHandler.config.EnableDebugLogging)
                Logger.LogTime("Logger is about to be disabled...");

            ConfigHandler.config.EnableDebugLogging = !ConfigHandler.config.EnableDebugLogging;

            if (ConfigHandler.config.EnableDebugLogging)
                Logger.LogTime("Logger has been enabled!");

            ConfigHandler.Save();
        }
    }
}
