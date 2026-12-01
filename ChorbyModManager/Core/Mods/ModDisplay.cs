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
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ChorbyModManager.Core.Mods
{
    public static class ModDisplayHandler
    {
        public static HashSet<string> modsDisplayed = new HashSet<string>();

        public static void TryDisplayMod(int id, string pathData, string pathIcon)
        {
            if (modsDisplayed.Contains(id.ToString())) return;

            string dataPath = Path.Combine(pathData, "data.json");
            string iconPath = Path.Combine(pathIcon, "icon.png");

            if (File.Exists(iconPath) && File.Exists(dataPath))
            {
                ModData data = JsonSerializer.Deserialize<ModData>(File.ReadAllText(dataPath));
                if (data != null)
                {
                    Fetcher.fetchedModData[id].dataMod = data;

                    ModDisplay displayer = new ModDisplay
                    {
                        Title = data.title,
                        Author = data.author,
                        Icon = new BitmapImage(new Uri(iconPath)),
                        Style = Application.Current.FindResource("BrowseModTheme") as Style,
                        Height = 210.0
                    };

                    BrowseView.display.Children.Add(displayer);
                    modsDisplayed.Add(data.modID);
                }
            }
        }
    }

    public class ModDisplay : Control
    {
        public static readonly int modID = -1;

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
    }
}