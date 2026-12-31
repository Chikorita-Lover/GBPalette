using Microsoft.Win32;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GBPalette
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ImportImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new()
            {
                Filter = "PNG (*.png)|*.png|BMP (*.bmp; *.dib; *.rle)|*.bmp;*.dib;*.rle"
            };

            if (dialog.ShowDialog() == true)
            {
                BitmapSource source = new BitmapImage(new(dialog.FileName));
                if (source.Palette == null)
                {
                    source = ConvertToIndexed(source);
                }

                ImagePreview.BitmapSource = source;
                PaletteBar.ActiveIndex = -1;
            }
        }

        private static FormatConvertedBitmap ConvertToIndexed(BitmapSource source)
        {
            FormatConvertedBitmap convertedBitmap = new();
            convertedBitmap.BeginInit();
            convertedBitmap.Source = source;
            convertedBitmap.DestinationPalette = new BitmapPalette(source, 256);
            convertedBitmap.DestinationFormat = PixelFormats.Indexed8;
            convertedBitmap.EndInit();

            return convertedBitmap;
        }
    }
}