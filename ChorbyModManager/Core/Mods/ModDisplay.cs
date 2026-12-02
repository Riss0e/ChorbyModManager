using System;
using System.Collections.Generic;
using System.IO;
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
        public static event Action<ModItem> onModReady;

        public static HashSet<int> displayedMods = new HashSet<int>();

        public static void TryDisplayMod(ModItem mod)
        {
            if (!displayedMods.Contains(mod.id))
            {
                string path;
                if (mod.infoMod.isAdded || mod.infoMod.isLiked)
                    path = Path.Combine(Helpers.cachePath, mod.id.ToString());
                else
                    path = Path.Combine(Helpers.tempPath, mod.id.ToString());

                if (mod.infoMod.isAdded)
                {
                    mod.State = ModState.Installed;
                }
                else
                {
                    mod.State = ModState.None;
                }

                displayedMods.Add(mod.id);

                Logger.Log($"Displaying mod {mod.id}");
                onModReady?.Invoke(mod);
            }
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

        public static readonly DependencyProperty ProgressProperty =
            DependencyProperty.Register(nameof(Progress), typeof(int), typeof(ModDisplay), new PropertyMetadata(0));
        public int Progress
        {
            get => (int)GetValue(ProgressProperty);
            set => SetValue(ProgressProperty, value);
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
            DependencyProperty.Register(nameof(State), typeof(ModState), typeof(ModDisplay), new PropertyMetadata(ModState.None));
        public ModState State
        {
            get => (ModState)GetValue(StateProperty);
            set => SetValue(StateProperty, value);
        }
    }
}