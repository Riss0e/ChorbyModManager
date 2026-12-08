using System.Windows;
using System.Windows.Controls;

namespace ChorbyModManager.Core.Mods
{
    public class TextItem : ObservableObject
    {
        private string contents = "";
        public string Contents { get => contents; set { contents = value; OnPropertyChanged(); } }
    }

    public class TextDisplay : Control
    {
        static TextDisplay()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(TextDisplay), new FrameworkPropertyMetadata(typeof(TextDisplay)));
        }

        public static readonly DependencyProperty ContentsProperty =
            DependencyProperty.Register(nameof(Contents), typeof(string), typeof(TextDisplay));
        public string Contents
        {
            get => GetValue(ContentsProperty).ToString();
            set => SetValue(ContentsProperty, value);
        }
    }
}
