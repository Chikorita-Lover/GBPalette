using GBPalette.Utils;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GBPalette.Views
{
    /// <summary>
    /// Interaction logic for ImagePreview.xaml
    /// </summary>
    public partial class ImagePreview : UserControl
    {
        public ObservableCollection<Color> Palette
        {
            get { return (ObservableCollection<Color>)GetValue(PaletteProperty); }
            set { SetValue(PaletteProperty, value); }
        }

        public static readonly DependencyProperty PaletteProperty =
            DependencyProperty.Register(nameof(Palette), typeof(ObservableCollection<Color>), typeof(ImagePreview), new PropertyMetadata(new ObservableCollection<Color>()));

        public BitmapSource BitmapSource
        {
            get { return (BitmapSource)GetValue(BitmapSourceProperty); }
            set { SetValue(BitmapSourceProperty, value); }
        }

        public static readonly DependencyProperty BitmapSourceProperty =
            DependencyProperty.Register(nameof(BitmapSource), typeof(BitmapSource), typeof(ImagePreview), new PropertyMetadata(null, OnBitmapSourceChanged));

        public bool ApplyColorCorrection
        {
            get { return (bool)GetValue(ApplyColorCorrectionProperty); }
            set { SetValue(ApplyColorCorrectionProperty, value); }
        }

        public static readonly DependencyProperty ApplyColorCorrectionProperty =
            DependencyProperty.Register(nameof(ApplyColorCorrectionToBitmap), typeof(bool), typeof(ImagePreview), new PropertyMetadata(false, OnBitmapSourceChanged));

        public BitmapSource FinalizedBitmap
        {
            get { return (BitmapSource)GetValue(FinalizedBitmapProperty); }
            set { SetValue(FinalizedBitmapProperty, value); }
        }

        public static readonly DependencyProperty FinalizedBitmapProperty =
            DependencyProperty.Register(nameof(FinalizedBitmap), typeof(BitmapSource), typeof(ImagePreview));

        public ImagePreview()
        {
            InitializeComponent();
            FinalizedBitmap = BitmapSource;
        }

        private static void OnBitmapSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ImagePreview imagePreview = (ImagePreview)d;
            BitmapSource source = imagePreview.BitmapSource;
            if (source.Palette == null)
            {
                source = ConvertToIndexed(source);
            }

            if (imagePreview.ApplyColorCorrection)
            {
                imagePreview.FinalizedBitmap = ApplyColorCorrectionToBitmap(source);
            }
            else
            {
                imagePreview.FinalizedBitmap = source;
            }
            
            imagePreview.Palette.Clear();
            foreach (Color color in source.Palette.Colors)
            {
                imagePreview.Palette.Add(color);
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

        private static BitmapSource ApplyColorCorrectionToBitmap(BitmapSource source)
        {
            BitmapPalette oldPalette = source.Palette;
            List<Color> colors = new(oldPalette.Colors.Count);
            foreach (Color color in oldPalette.Colors)
            {
                colors.Add(ColorCorrection.ApplyColorCorrection(color));
            }

            int width = source.PixelWidth;
            int height = source.PixelHeight;

            int stride = (width * source.Format.BitsPerPixel + 7) / 8;
            byte[] pixels = new byte[stride * height];
            source.CopyPixels(pixels, stride, 0);

            return BitmapSource.Create(
                width, height, source.DpiX, source.DpiY,
                source.Format, new BitmapPalette(colors), pixels, stride
                );
        }
    }
}
