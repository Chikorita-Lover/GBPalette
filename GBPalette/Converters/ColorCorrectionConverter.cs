using GBPalette.Utils;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GBPalette.Converters
{
    internal class ColorCorrectionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Color color = (Color)value;
            return ColorCorrection.ApplyColorCorrection(color);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
