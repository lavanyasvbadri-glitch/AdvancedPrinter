using System;
using System.Drawing.Printing;
using System.Threading.Tasks;

namespace AdvancedPrinter
{
    public static class PdfPrintCore
    {
        public static Task PrintPdf(string path, Program.PrintSettings settings)
        {
            // This function uses MuPdfWrapper to render and PrintDocument for printing.
            return Task.Run(() =>
            {
                using var doc = MuPdfWrapper.Open(path);
                int pageCount = doc.PageCount;
                int from = Math.Max(1, settings.FromPage);
                int to = settings.ToPage <= 0 ? pageCount : Math.Min(settings.ToPage, pageCount);

                var pd = new PrintDocument();
                if (!string.IsNullOrEmpty(settings.PrinterName)) pd.PrinterSettings.PrinterName = settings.PrinterName;
                pd.PrinterSettings.Copies = (short)Math.Max(1, settings.Copies);
                pd.PrinterSettings.FromPage = from;
                pd.PrinterSettings.ToPage = to;
                pd.PrinterSettings.PrintRange = PrintRange.SomePages;

                int current = from - 1;
                pd.PrintPage += (s, e) =>
                {
                    var bmp = doc.RenderPageToBitmap(current, (int)e.Graphics.DpiX, (int)e.Graphics.DpiY, e.PageBounds.Width, e.PageBounds.Height, settings.ScaleMode, settings.AutoRotate);
                    e.Graphics.DrawImage(bmp, e.MarginBounds);
                    bmp.Dispose();
                    current++;
                    e.HasMorePages = current <= (to - 1);
                };

                pd.Print();
            });
        }
    }
}
