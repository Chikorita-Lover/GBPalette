using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GBPalette.Views
{
    /// <summary>
    /// Interaction logic for ColorBox.xaml
    /// </summary>
    public partial class ColorBox : UserControl
    {
        public Color Color
        {
            get { return (Color)GetValue(ColorProperty); }
            set { SetValue(ColorProperty, value); }
        }

        public static readonly DependencyProperty ColorProperty =
            DependencyProperty.Register(nameof(Color), typeof(Color), typeof(ColorBox));

        public ColorBox()
        {
            InitializeComponent();
        }
    }
}
