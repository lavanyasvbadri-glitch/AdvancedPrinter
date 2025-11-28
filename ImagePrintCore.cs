using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Threading.Tasks;

namespace AdvancedPrinter
{
    public static class ImagePrintCore
    {
        public static Task PrintImage(string path, Program.PrintSettings settings)
        {
            return Task.Run(() =>
            {
                using var img = Image.FromFile(path);
                var pd = new PrintDocument();
                if (!string.IsNullOrEmpty(settings.PrinterName)) pd.PrinterSettings.PrinterName = settings.PrinterName;
                pd.PrinterSettings.Copies = (short)Math.Max(1, settings.Copies);

                pd.PrintPage += (s, e) =>
                {
                    var bounds = e.MarginBounds;
                    Rectangle target = Helpers.GetScaledRect(img.Width, img.Height, bounds);
                    e.Graphics.DrawImage(img, target);
                    e.HasMorePages = false;
                };

                pd.Print();
            });
        }
    }
}
