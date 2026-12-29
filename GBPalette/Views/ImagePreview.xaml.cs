using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace GBPalette.Views
{
    /// <summary>
    /// Interaction logic for ImagePreview.xaml
    /// </summary>
    public partial class ImagePreview : UserControl
    {
        public BitmapSource BitmapSource
        {
            get { return (BitmapSource)GetValue(BitmapSourceProperty); }
            set { SetValue(BitmapSourceProperty, value); }
        }

        public static readonly DependencyProperty BitmapSourceProperty =
            DependencyProperty.Register(nameof(BitmapSource), typeof(BitmapSource), typeof(ImagePreview));

        public ImagePreview()
        {
            InitializeComponent();
        }
    }
}
