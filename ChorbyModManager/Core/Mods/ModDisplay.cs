using ChorbyModManager.Properties;
using ChorbyModManager.Views.Model;
using ChorbyModManager.Views.View;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ChorbyModManager.Core.Mods
{
    public static class ModDisplayHandler
    {
        public static HashSet<int> modsDisplayed = new HashSet<int>();
        public static event Action<ModItem> onModReady;

        public static void TryDisplayMod(int id, string pathData, string pathIcon)
        {
            if (modsDisplayed.Contains(id)) return;

            if (File.Exists(pathData) && File.Exists(pathIcon))
            {
                ModData data = JsonSerializer.Deserialize<ModData>(File.ReadAllText(pathData));
                if (data != null)
                {
                    ModItem item = Fetcher.fetchedModData[id];
                    item.dataMod = data;
                    item.dataIcon = LoadIcon(pathIcon);
                    
                    if (false) // if the mod is already installed in Mods
                    {
                        item.State = DownloadState.Done;
                    }
                    else
                    {
                        item.State = DownloadState.Ready;
                    }

                    modsDisplayed.Add(id);
                    onModReady?.Invoke(item);
                }
            }
        }

        private static ImageSource LoadIcon(string path)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
    }

    public class ModDisplay : Control
    {
        static ModDisplay()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(ModDisplay), new FrameworkPropertyMetadata(typeof(ModDisplay)));
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(ImageSource), typeof(ModDisplay));
        public ImageSource Icon
        {
            get => (ImageSource)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(ModDisplay));
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty AuthorProperty =
            DependencyProperty.Register(nameof(Author), typeof(string), typeof(ModDisplay));
        public string Author
        {
            get => (string)GetValue(AuthorProperty);
            set => SetValue(AuthorProperty, value);
        }

        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(ModDisplay));
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register(nameof(CommandParameter), typeof(object), typeof(ModDisplay));
        public object CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        public static readonly DependencyProperty StateProperty =
            DependencyProperty.Register(nameof(State), typeof(DownloadState), typeof(ModDisplay), new PropertyMetadata(DownloadState.Ready));
        public DownloadState State
        {
            get => (DownloadState)GetValue(StateProperty);
            set => SetValue(StateProperty, value);
        }
    }
}