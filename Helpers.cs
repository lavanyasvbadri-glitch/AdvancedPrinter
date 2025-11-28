using System.Drawing;

namespace AdvancedPrinter
{
    public static class Helpers
    {
        public static Rectangle GetScaledRect(int imgW, int imgH, Rectangle bounds)
        {
            float ratio = System.Math.Min((float)bounds.Width / imgW, (float)bounds.Height / imgH);
            int w = (int)(imgW * ratio);
            int h = (int)(imgH * ratio);
            int x = bounds.X + (bounds.Width - w) / 2;
            int y = bounds.Y + (bounds.Height - h) / 2;
            return new Rectangle(x, y, w, h);
        }
    }
}
