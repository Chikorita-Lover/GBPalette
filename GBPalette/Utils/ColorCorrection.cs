using System.Numerics;
using System.Windows.Media;

namespace GBPalette.Utils
{
    static class ColorCorrection
    {
        private const float Lum = 0.91f;
        private const float TargetGamma = 2.2f;
        private const float DisplayGamma = 2.2f;

        public static Color ApplyColorCorrection(Color color)
        {
            Vector3 rgb = new(color.R / 255f, color.G / 255f, color.B / 255f);
            rgb = ApplyColorCorrection(rgb) * 255;
            return Color.FromRgb((byte)Math.Round(rgb.X), (byte)Math.Round(rgb.Y), (byte)Math.Round(rgb.Z));
        }

        public static Vector3 ApplyColorCorrection(Vector3 color)
        {
            Vector3 result = new(color.X, color.Y, color.Z);

            result.X = Math.Clamp(MathF.Pow(result.X, TargetGamma - 1f) * Lum, 0f, 1f);
            result.Y = Math.Clamp(MathF.Pow(result.Y, TargetGamma - 1f) * Lum, 0f, 1f);
            result.Z = Math.Clamp(MathF.Pow(result.Z, TargetGamma - 1f) * Lum, 0f, 1f);

            result = ApplyColorProfile(result);

            result.X = Math.Clamp(MathF.Pow(result.X, 1f / DisplayGamma), 0f, 1f);
            result.Y = Math.Clamp(MathF.Pow(result.Y, 1f / DisplayGamma), 0f, 1f);
            result.Z = Math.Clamp(MathF.Pow(result.Z, 1f / DisplayGamma), 0f, 1f);

            return result;
        }

        private static Vector3 ApplyColorProfile(Vector3 color)
        {
            return new()
            {
                X = 0.905f * color.X + 0.195f * color.Y - 0.10f * color.Z,
                Y = 0.10f * color.X + 0.65f * color.Y + 0.25f * color.Z,
                Z = 0.1575f * color.X + 0.1425f * color.Y + 0.70f * color.Z
            };
        }
    }
}
