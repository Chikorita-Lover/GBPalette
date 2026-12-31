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
            DependencyProperty.Register(nameof(ApplyColorCorrectionToBitmap), typeof(bool), typeof(ImagePreview), new PropertyMetadata(false, OnApplyColorCorrectionChanged));

        public BitmapSource FinalizedBitmap
        {
            get { return (BitmapSource)GetValue(FinalizedBitmapProperty); }
            set { SetValue(FinalizedBitmapProperty, value); }
        }

        public static readonly DependencyProperty FinalizedBitmapProperty =
            DependencyProperty.Register(nameof(FinalizedBitmap), typeof(BitmapSource), typeof(ImagePreview));

        public int Zoom
        {
            get { return (int)GetValue(ZoomProperty); }
            set { SetValue(ZoomProperty, value); }
        }

        public static readonly DependencyProperty ZoomProperty =
            DependencyProperty.Register(nameof(Zoom), typeof(int), typeof(ImagePreview), new PropertyMetadata(1, OnScaleChanged));

        public ImagePreview()
        {
            InitializeComponent();
            FinalizedBitmap = BitmapSource;
            Palette.CollectionChanged += Palette_CollectionChanged;
        }

        private void UpdateFinalizedBitmap(bool updatePalette)
        {
            FinalizedBitmap = ApplyColorCorrection ? ApplyColorCorrectionToBitmap(BitmapSource) : BitmapSource;

            if (updatePalette)
            {
                try
                {
                    Palette.Clear();
                    foreach (Color color in BitmapSource.Palette.Colors)
                    {
                        Palette.Add(color);
                    }
                }
                catch (InvalidOperationException) { }
            }
        }

        private void UpdateImageDimensions()
        {
            DpiScale dpi = VisualTreeHelper.GetDpi(this);
            Image.Height = FinalizedBitmap.PixelHeight / dpi.DpiScaleY * Zoom;
            Image.Width = FinalizedBitmap.PixelWidth / dpi.DpiScaleX * Zoom;
        }

        private void Palette_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Replace)
            {
                BitmapSource = CreatePaletteSwap(BitmapSource, new BitmapPalette(Palette));
                UpdateFinalizedBitmap(false);
            }
        }

        private static void OnApplyColorCorrectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ImagePreview imagePreview = (ImagePreview)d;
            imagePreview.UpdateFinalizedBitmap(false);
        }

        private static void OnBitmapSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ImagePreview imagePreview = (ImagePreview)d;
            imagePreview.UpdateFinalizedBitmap(true);
            imagePreview.UpdateImageDimensions();
        }

        private static void OnScaleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ImagePreview imagePreview = (ImagePreview)d;
            imagePreview.UpdateImageDimensions();
        }

        private static BitmapSource ApplyColorCorrectionToBitmap(BitmapSource source)
        {
            BitmapPalette oldPalette = source.Palette;
            List<Color> colors = new(oldPalette.Colors.Count);
            foreach (Color color in oldPalette.Colors)
            {
                colors.Add(ColorCorrection.ApplyColorCorrection(color));
            }

            return CreatePaletteSwap(source, new BitmapPalette(colors));
        }

        private static BitmapSource CreatePaletteSwap(BitmapSource source, BitmapPalette palette)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;

            int stride = (width * source.Format.BitsPerPixel + 7) / 8;
            byte[] pixels = new byte[stride * height];
            source.CopyPixels(pixels, stride, 0);

            return BitmapSource.Create(
                width, height, source.DpiX, source.DpiY,
                source.Format, palette, pixels, stride
                );
        }
    }
}
