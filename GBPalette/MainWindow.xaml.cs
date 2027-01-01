using Microsoft.Win32;
using System.IO;
using System.Text;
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
        private static readonly Dictionary<string, string> AllowedFileExtensions = new()
        {
            { "PNG", "*.png" },
            { "JPEG", "*.jpg; *.jpeg; *.jpe; *.jfif; *.exif" },
            { "TIFF", "*.tiff; *.tif" },
            { "GIF", "*.gif" },
            { "BMP", "*.bmp; *.dib; *.rle" }
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ImportImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new()
            {
                Filter = CreateDialogFilter()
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
                Filter = CreateDialogFilter()
            };

            if (dialog.ShowDialog() == true)
            {
                using (FileStream stream = new(dialog.FileName, FileMode.Create))
                {
                    BitmapEncoder encoder = CreateBitmapEncoder(Path.GetExtension(dialog.FileName));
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

        private static BitmapEncoder CreateBitmapEncoder(string extension)
        {
            return extension switch
            {
                ".png" => new PngBitmapEncoder(),
                ".jpg" or ".jpeg" or ".jpe" or ".jfif" or ".exif" => new JpegBitmapEncoder(),
                ".tiff" or ".tif" => new TiffBitmapEncoder(),
                ".gif" => new GifBitmapEncoder(),
                ".bmp" or ".dib" or ".rle" => new BmpBitmapEncoder(),
                _ => throw new NotImplementedException()
            };
        }

        private static string CreateDialogFilter()
        {
            StringBuilder filter = new();
            foreach (KeyValuePair<string, string> pair in AllowedFileExtensions)
            {
                string value = pair.Value;
                filter.Append(pair.Key);
                filter.Append($" ({value})|{value}|");
            }
            filter.Remove(filter.Length - 1, 1);
            return filter.ToString();
        }
    }
}