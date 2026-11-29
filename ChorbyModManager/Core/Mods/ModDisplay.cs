using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ChorbyModManager.Core.Mods
{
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
    }
}