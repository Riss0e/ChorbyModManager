using ChorbyModManager.Views.Model;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ChorbyModManager.Core.Mods
{
    public static class ModDisplayHandler
    {
        public static event Action<ModItem> OnModReadyLibrary;
        public static event Action<ModItem> OnModReadyBrowse;

        public static HashSet<int> displayedModsLibrary = new HashSet<int>();
        public static HashSet<int> displayedModsBrowse = new HashSet<int>();

        public static void TryDisplayModBrowse(ModItem mod)
        {
            if (!displayedModsBrowse.Contains(mod.id))
            {
                MainViewModel.OnPageSwitch += mod.PageSwitched;

                if (mod.infoMod.IsAdded)
                    mod.State = ModState.Installed;
                else
                    mod.State = ModState.None;
                mod.Favorite = mod.infoMod.IsLiked;
                mod.Secret = ConfigHandler.config.SecretFavoriteStyle;

                displayedModsBrowse.Add(mod.id);

                Logger.Log($"Displaying mod Browse: {mod.id}");
                OnModReadyBrowse?.Invoke(mod);
            }
        }

        public static void TryDisplayModLibrary(ModItem mod)
        {
            if (!displayedModsLibrary.Contains(mod.id))
            {
                mod.Enabled = mod.infoMod.IsActive;
                mod.Favorite = mod.infoMod.IsLiked;
                mod.Secret = ConfigHandler.config.SecretFavoriteStyle;

                displayedModsLibrary.Add(mod.id);

                MainViewModel.OnPageSwitch += mod.PageSwitched;

                Logger.Log($"Displaying mod Library: {mod.id}");
                OnModReadyLibrary?.Invoke(mod);
            }
        }

        public static void TryRemoveModLibrary(ModItem mod)
        {
            mod.Enabled = false;
            if (displayedModsLibrary.Contains(mod.id))
            {
                displayedModsLibrary.Remove(mod.id);

                MainViewModel.OnPageSwitch -= mod.PageSwitched;

                Logger.Log($"Removing mod Library: {mod.id}");
                OnModReadyLibrary?.Invoke(mod);
            }
        }

        internal static void RefreshMod(ModItem mod, bool browser)
        {
            if (browser)
                OnModReadyBrowse?.Invoke(mod);
            else
                OnModReadyLibrary?.Invoke(mod);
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

        public static readonly DependencyProperty VersionProperty =
            DependencyProperty.Register(nameof(Version), typeof(string), typeof(ModDisplay));
        public string Version
        {
            get => (string)GetValue(VersionProperty);
            set => SetValue(VersionProperty, value);
        }

        public static readonly DependencyProperty FavoriteProperty =
            DependencyProperty.Register(nameof(Favorite), typeof(bool), typeof(ModDisplay));
        public bool Favorite
        {
            get => (bool)GetValue(FavoriteProperty);
            set => SetValue(FavoriteProperty, value);
        }

        public static readonly DependencyProperty SecretProperty =
            DependencyProperty.Register(nameof(Secret), typeof(bool), typeof(ModDisplay));
        public bool Secret
        {
            get => (bool)GetValue(SecretProperty);
            set => SetValue(SecretProperty, value);
        }

        public static readonly DependencyProperty InfoProperty =
            DependencyProperty.Register(nameof(Info), typeof(bool), typeof(ModDisplay));
        public bool Info
        {
            get => (bool)GetValue(InfoProperty);
            set => SetValue(InfoProperty, value);
        }

        public static readonly DependencyProperty DescProperty =
            DependencyProperty.Register(nameof(Desc), typeof(string), typeof(ModDisplay));
        public string Desc
        {
            get => (string)GetValue(DescProperty);
            set => SetValue(DescProperty, value);
        }

        public static readonly DependencyProperty ProgressProperty =
            DependencyProperty.Register(nameof(Progress), typeof(int), typeof(ModDisplay), new PropertyMetadata(0));
        public int Progress
        {
            get => (int)GetValue(ProgressProperty);
            set => SetValue(ProgressProperty, value);
        }

        public static readonly DependencyProperty EnabledProperty =
            DependencyProperty.Register(nameof(Enabled), typeof(bool), typeof(ModDisplay));
        public bool Enabled
        {
            get => (bool)GetValue(EnabledProperty);
            set => SetValue(EnabledProperty, value);
        }

        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(ModDisplay));
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public static readonly DependencyProperty Command1Property =
            DependencyProperty.Register(nameof(Command1), typeof(ICommand), typeof(ModDisplay));
        public ICommand Command1
        {
            get => (ICommand)GetValue(Command1Property);
            set => SetValue(Command1Property, value);
        }

        public static readonly DependencyProperty Command2Property =
            DependencyProperty.Register(nameof(Command2), typeof(ICommand), typeof(ModDisplay));
        public ICommand Command2
        {
            get => (ICommand)GetValue(Command2Property);
            set => SetValue(Command2Property, value);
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