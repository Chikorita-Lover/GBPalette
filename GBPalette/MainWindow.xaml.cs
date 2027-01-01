using Microsoft.Win32;
using System.IO;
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
                BitmapImage image = new BitmapImage();
                BitmapSource source = image;
                image.BeginInit();
                image.UriSource = new(dialog.FileName);
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                image.Freeze();
                
                if (image.Palette == null)
                {
                    source = ConvertToIndexed(image);
                }

                ImagePreview.BitmapSource = source;
                PaletteBar.ActiveIndex = -1;
            }
        }

        private void ExportImageButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new()
            {
                Filter = "PNG (*.png)|*.png"
            };

            if (dialog.ShowDialog() == true)
            {
                using (FileStream stream = new(dialog.FileName, FileMode.Create))
                {
                    BitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(ImagePreview.BitmapSource));
                    encoder.Save(stream);
                }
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