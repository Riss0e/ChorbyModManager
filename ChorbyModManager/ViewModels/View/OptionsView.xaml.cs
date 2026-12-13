using ChorbyModManager.Core;
using ChorbyModManager.Core.Mods;
using Microsoft.Win32;
using Ookii.Dialogs.Wpf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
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
        public static event Action RefreshUnfavorite;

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

        private bool CheckWorkshopPath()
        {
            if (Helpers.workshopPath == null && ConfigHandler.config.GamePath != null && Directory.Exists(ConfigHandler.config.GamePath) && File.Exists(Path.Combine(ConfigHandler.config.GamePath, "Content Warning.exe")))
            {
                string check = Path.Combine(Directory.GetParent(ConfigHandler.config.GamePath).Parent.FullName, "workshop", "content", "2881650");
                if (Directory.Exists(check))
                {
                    Helpers.workshopPath = check;
                }
            }

            return Helpers.workshopPath != null;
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
                        Description = "Select Content Warning.exe folder",
                        UseDescriptionForTitle = true
                    };

                    if (dialog.ShowDialog() == true)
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

        private void Button_Workshop(object sender, RoutedEventArgs e)
        {
            if (Helpers.localPath != null && CheckWorkshopPath())
            {
                Process.Start("explorer.exe", Helpers.workshopPath);
            }
            else
            {
                MessageBox.Show("Workshop folder does not exist!", "Folder not found!");
            }
        }

        private void Button_PackExport1(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show($"Do you want to include local mods in the collection?", "Exporting...", MessageBoxButton.YesNoCancel);

            string[] check = Array.Empty<string>();
            if (result == MessageBoxResult.Yes)
                check = ExportLocal();
            else if (result == MessageBoxResult.Cancel)
                return;

            IEnumerable<ModItem> all = ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.IsAdded);

            if (all.Count() == 0 && check.Length == 0)
            {
                MessageBox.Show($"No mods found to export!", "No mods found!");
                return;
            }

            CollectionHandler.ExportAndSave(all.ToArray(), check);
        }

        private void Button_PackExport2(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show($"Do you want to include local mods in the collection?", "Exporting...", MessageBoxButton.YesNoCancel);

            string[] check = Array.Empty<string>();
            if (result == MessageBoxResult.Yes)
                check = ExportLocal();
            else if (result == MessageBoxResult.Cancel)
                return;

            IEnumerable<ModItem> all = ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.IsActive);

            if (all.Count() == 0 && check.Length == 0)
            {
                MessageBox.Show($"No mods found to export!", "No mods found!");
                return;
            }

            CollectionHandler.ExportAndSave(all.ToArray(), check);
        }

        private void Button_PackExport3(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show($"Do you want to include local mods in the collection?", "Exporting...", MessageBoxButton.YesNoCancel);

            string[] check = Array.Empty<string>();
            if (result == MessageBoxResult.Yes)
                check = ExportLocal();
            else if (result == MessageBoxResult.Cancel)
                return;

            IEnumerable<ModItem> all = ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.IsLiked);

            if (all.Count() == 0 && check.Length == 0)
            {
                MessageBox.Show($"No mods found to export!", "No mods found!");
                return;
            }

            CollectionHandler.ExportAndSave(all.ToArray(), check);
        }

        private void Button_PackImport1(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Import Collection...",
                Filter = "Chorby Mod Collection (*.cmc)|*.cmc",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() == true)
            {
                CollectionHandler.Import(dialog.FileName, 1);
            }
        }

        private void Button_PackImport2(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Import Collection (and replace enabled)...",
                Filter = "Chorby Mod Collection (*.cmc)|*.cmc",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() == true)
            {
                CollectionHandler.Import(dialog.FileName, 2);
            }
        }

        private void Button_PackImport3(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Import Collection (and enable)...",
                Filter = "Chorby Mod Collection (*.cmc)|*.cmc",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dialog.ShowDialog() == true)
            {
                CollectionHandler.Import(dialog.FileName, 3);
            }
        }

        private void Button_Enable(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values)
            {
                item.infoMod.IsActive = true;
                item.Enabled = true;
            }
        }

        private void Button_Disable(object sender, RoutedEventArgs e)
        {
            foreach (ModItem item in ModInfoHandler.downloadedMods.Values)
            {
                item.infoMod.IsActive = false;
                item.Enabled = false;
            }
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

            RefreshUnfavorite?.Invoke();
        }

        private void Button_DeleteDisabled(object sender, RoutedEventArgs e)
        {
            if (ModInfoHandler.downloadedMods.Count == 0)
            {
                MessageBox.Show($"No mods installed!", "No mods found!");
                return;
            }

            IEnumerable<ModItem> mods = ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.IsAdded && !x.infoMod.IsActive);

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete {mods.Count()} disabled mods?", "Are you sure?", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                foreach (ModItem item in mods.ToArray())
                {
                    item.infoMod.IsAdded = false;
                    item.infoMod.IsActive = false;
                    if (item.Favorite)
                        File.Delete(Path.Combine(Helpers.cachePath, item.id.ToString(), "mod.dll"));
                    else
                    {
                        Directory.Delete(Path.Combine(Helpers.cachePath, item.id.ToString()), true);
                        ModInfoHandler.downloadedMods.Remove(item.id);
                    }
                    item.State = ModState.None;

                    ModDisplayHandler.TryRemoveModLibrary(item);
                }
            }
        }

        private void Button_Delete(object sender, RoutedEventArgs e)
        {
            if (ModInfoHandler.downloadedMods.Count == 0)
            {
                MessageBox.Show($"No mods installed!", "No mods found!");
                return;
            }

            IEnumerable<ModItem> mods = ModInfoHandler.downloadedMods.Values.Where(x => x.infoMod.IsAdded);

            MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete ALL {mods.Count()} mods?", "Are you sure?", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                foreach (ModItem item in mods.ToArray())
                {
                    item.infoMod.IsAdded = false;
                    item.infoMod.IsActive = false;
                    if (item.Favorite)
                        File.Delete(Path.Combine(Helpers.cachePath, item.id.ToString(), "mod.dll"));
                    else
                    {
                        Directory.Delete(Path.Combine(Helpers.cachePath, item.id.ToString()), true);
                        ModInfoHandler.downloadedMods.Remove(item.id);
                    }
                    item.State = ModState.None;

                    ModDisplayHandler.TryRemoveModLibrary(item);
                }
            }
        }

        private void Button_WorkshopExtract(object sender, RoutedEventArgs e)
        {
            if (CheckWorkshopPath())
            {
                if (Directory.GetDirectories(Helpers.workshopPath).Length == 0)
                {
                    MessageBox.Show($"Workshop folder has no mods!", "No workshop mods found!");
                    return;
                }

                SaveFileDialog dialog = new SaveFileDialog
                {
                    Title = "Save backup as",
                    Filter = "Compressed File (*.zip)|*.zip",
                    FileName = "Extracted Content Warning workshop mods",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
                };

                if (dialog.ShowDialog() == true)
                {
                    if (File.Exists(dialog.FileName))
                        File.Delete(dialog.FileName);

                    ZipFile.CreateFromDirectory(Helpers.workshopPath, dialog.FileName, CompressionLevel.Optimal, false);
                }
            }
        }

        private void Button_WorkshopDelete(object sender, RoutedEventArgs e)
        {
            if (CheckWorkshopPath())
            {
                string[] check = Directory.GetDirectories(Helpers.workshopPath);

                if (check.Length == 0)
                {
                    MessageBox.Show($"Workshop folder has no mods!", "No workshop mods found!");
                    return;
                }

                VistaFolderBrowserDialog dialog = new VistaFolderBrowserDialog
                {
                    SelectedPath = check[0],
                    Description = "Delete mod(s) | Use another tab to see what is in each folder (Open workshop folder button)",
                    UseDescriptionForTitle = true,
                    Multiselect = true
                };

                if (dialog.ShowDialog() == true)
                {
                    MessageBoxResult result = MessageBox.Show($"Delete {dialog.SelectedPaths.Length} mods from workshop folder?", "Are you sure?", MessageBoxButton.YesNo);

                    if (result == MessageBoxResult.Yes)
                    {
                        foreach (string path in dialog.SelectedPaths)
                        {
                            if (Directory.GetParent(path)?.FullName == Helpers.workshopPath)
                            {
                                Directory.Delete(path, true);
                                Directory.CreateDirectory(path);
                            }
                        }
                    }
                }
            }
        }

        private void Button_WorkshopDeleteAll(object sender, RoutedEventArgs e)
        {
            if (CheckWorkshopPath())
            {
                string[] all = Directory.GetDirectories(Helpers.workshopPath);

                MessageBoxResult result = MessageBox.Show($"Delete ALL {all.Length} mods from workshop folder?", "Are you sure?", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    foreach (string path in all)
                    {
                        if (Directory.GetParent(path)?.FullName == Helpers.workshopPath)
                        {
                            Directory.Delete(path, true);
                            Directory.CreateDirectory(path);
                        }
                    }
                }
            }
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

        private string[] ExportLocal()
        {
            if (Helpers.localPath == null || !Directory.Exists(Helpers.localPath))
            {
                MessageBox.Show($"Locals folder does not exist!", "No local mods found!");
                return Array.Empty<string>();
            }

            string[] check = Directory.GetDirectories(Helpers.localPath);

            if (check.Length == 0)
            {
                MessageBox.Show($"Locals folder has no mods!", "No local mods found!");
                return Array.Empty<string>();
            }

            VistaFolderBrowserDialog dialog = new VistaFolderBrowserDialog
            {
                SelectedPath = check[0],
                Description = "Select folders to upload...",
                UseDescriptionForTitle = true,
                Multiselect = true
            };

            if (dialog.ShowDialog() == true)
            {
                List<string> add = new List<string>();
                foreach (string path in dialog.SelectedPaths)
                {
                    if (Directory.GetParent(path)?.FullName == Helpers.localPath)
                    {
                        add.Add(path);
                    }
                }
                return add.ToArray();
            }
            return Array.Empty<string>();
        }
    }
}
