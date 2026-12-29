using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace GBPalette.Converters
{
    internal class ColorCorrectionConverter : IValueConverter
    {
        private const float Lum = 0.91f;
        private const float TargetGamma = 2.2f;
        private const float DisplayGamma = 2.2f;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Color source = (Color)value;
            float r = source.R / 255f;
            float g = source.G / 255f;
            float b = source.B / 255f;

            r = Math.Clamp(MathF.Pow(r, TargetGamma - 1f) * Lum, 0f, 1f);
            g = Math.Clamp(MathF.Pow(g, TargetGamma - 1f) * Lum, 0f, 1f);
            b = Math.Clamp(MathF.Pow(b, TargetGamma - 1f) * Lum, 0f, 1f);

            (r, g, b) = ApplyColorProfile(r, g, b);

            r = Math.Clamp(MathF.Pow(r, 1f / DisplayGamma), 0f, 1f);
            g = Math.Clamp(MathF.Pow(g, 1f / DisplayGamma), 0f, 1f);
            b = Math.Clamp(MathF.Pow(b, 1f / DisplayGamma), 0f, 1f);

            return Color.FromRgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private static (float, float, float) ApplyColorProfile(float r, float g, float b)
        {
            float r2 = 0.905f * r + 0.195f * g - 0.10f * b;
            float g2 = 0.10f * r + 0.65f * g + 0.25f * b;
            float b2 = 0.1575f * r + 0.1425f * g + 0.70f * b;
            return (r2, g2, b2);
        }
    }
}
