using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GBPalette.Converters
{
    internal class RGBConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            byte r = From31To255((int)values[0]);
            byte g = From31To255((int)values[1]);
            byte b = From31To255((int)values[2]);

            return Color.FromRgb(r, g, b);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            Color color = (Color)value;

            return [From255To31(color.R), From255To31(color.G), From255To31(color.B)];
        }

        private static byte From31To255(int value)
        {
            return (byte)(value * 255 / 31);
        }

        private static int From255To31(byte value)
        {
            return (byte)(value * 31 / 255);
        }
    }
}
