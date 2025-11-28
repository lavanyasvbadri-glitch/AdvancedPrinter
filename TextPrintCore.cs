using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Threading.Tasks;

namespace AdvancedPrinter
{
    public static class TextPrintCore
    {
        public static Task PrintText(string path, Program.PrintSettings settings)
        {
            return Task.Run(() =>
            {
                var text = File.ReadAllText(path);
                var pd = new PrintDocument();
                if (!string.IsNullOrEmpty(settings.PrinterName)) pd.PrinterSettings.PrinterName = settings.PrinterName;

                pd.PrintPage += (s, e) =>
                {
                    e.Graphics.DrawString(text, new Font("Consolas", 10), Brushes.Black, e.MarginBounds);
                    e.HasMorePages = false;
                };

                pd.Print();
            });
        }
    }
}
