using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvancedPrinter
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Simple launcher: if args provided and first arg is -print, run CLI print; else open GUI.
            if (args.Length > 0 && args[0].Equals("-print", StringComparison.OrdinalIgnoreCase) && args.Length > 1)
            {
                var path = args[1];
                var settings = new PrintSettings { Silent = true, ShowDialog = false };
                var parsed = new ParsedArgs { Action = "print", Path = path, Settings = settings };
                HandlePrint(parsed).Wait();
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new PrinterForm());
        }

        // A small subset of the full implementation focusing on CLI/GUI stub and wiring.
        // For full project, see MuPdfWrapper.cs + README on how to add MuPDF native DLLs.
        public class PrintSettings
        {
            public string PrinterName = "";
            public bool Silent = false;
            public int Copies = 1;
            public bool Duplex = false;
            public int FromPage = 1;
            public int ToPage = -1;
            public string ScaleMode = "Fit";
            public bool AutoRotate = true;
            public bool ShowDialog = true;
        }

        public class ParsedArgs
        {
            public string Action = "";
            public string Path = "";
            public PrintSettings Settings = new PrintSettings();
        }

        static async Task HandlePrint(ParsedArgs parsed)
        {
            var path = parsed.Path;
            var settings = parsed.Settings;

            var files = new System.Collections.Generic.List<string>();
            if (Directory.Exists(path))
            {
                var exts = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".bmp", ".tiff", ".txt" };
                files.AddRange(Directory.GetFiles(path).Where(f => exts.Contains(Path.GetExtension(f).ToLowerInvariant())).OrderBy(f => f));
            }
            else if (File.Exists(path))
            {
                files.Add(path);
            }
            else
            {
                Console.Error.WriteLine($"File/folder not found: {path}");
                return;
            }

            foreach (var f in files)
            {
                Console.WriteLine("Printing: " + f);
                var ext = Path.GetExtension(f).ToLowerInvariant();
                if (ext == ".pdf")
                {
                    await PdfPrintCore.PrintPdf(f, settings);
                }
                else if (new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tiff" }.Contains(ext))
                {
                    await ImagePrintCore.PrintImage(f, settings);
                }
                else if (ext == ".txt")
                {
                    await TextPrintCore.PrintText(f, settings);
                }
                else
                {
                    Console.WriteLine("Unsupported file type: " + f);
                }
            }
        }
    }
}
