using Microsoft.Win32;
using System.Windows;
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
                ImagePreview.BitmapSource = new BitmapImage(new(dialog.FileName));
            }
        }
    }
}