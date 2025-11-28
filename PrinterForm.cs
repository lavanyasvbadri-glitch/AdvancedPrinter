using System;
using System.IO;
using System.Windows.Forms;

namespace AdvancedPrinter
{
    public class PrinterForm : Form
    {
        TextBox txtPath;
        Button btnBrowse, btnPrint;
        CheckBox chkSilent;
        NumericUpDown nudCopies;
        ComboBox cmbScale;
        CheckBox chkDuplex;

        public PrinterForm()
        {
            Text = "AdvancedPrinter";
            Width = 700; Height = 170;
            txtPath = new TextBox { Left = 12, Top = 12, Width = 520 };
            btnBrowse = new Button { Left = 540, Top = 10, Width = 70, Text = "Browse" };
            btnPrint = new Button { Left = 620, Top = 10, Width = 60, Text = "Print" };
            chkSilent = new CheckBox { Left = 12, Top = 44, Text = "Silent" };
            nudCopies = new NumericUpDown { Left = 100, Top = 42, Minimum = 1, Maximum = 50, Value = 1 };
            cmbScale = new ComboBox { Left = 200, Top = 42, Width = 120 };
            cmbScale.Items.AddRange(new[] { "Fit", "ActualSize", "Shrink" });
            cmbScale.SelectedIndex = 0;
            chkDuplex = new CheckBox { Left = 340, Top = 44, Text = "Duplex" };

            Controls.AddRange(new Control[] { txtPath, btnBrowse, btnPrint, chkSilent, nudCopies, cmbScale, chkDuplex });

            btnBrowse.Click += (s, e) =>
            {
                using var dlg = new OpenFileDialog();
                dlg.Filter = "Supported files|*.pdf;*.jpg;*.jpeg;*.png;*.bmp;*.tiff;*.txt|All files|*.*";
                if (dlg.ShowDialog() == DialogResult.OK) txtPath.Text = dlg.FileName;
            };

            btnPrint.Click += async (s, e) =>
            {
                var path = txtPath.Text.Trim();
                if (string.IsNullOrEmpty(path) || (!File.Exists(path) && !Directory.Exists(path)))
                {
                    MessageBox.Show("Select a valid file or folder.");
                    return;
                }
                var settings = new Program.PrintSettings
                {
                    Silent = chkSilent.Checked,
                    ShowDialog = !chkSilent.Checked,
                    Copies = (int)nudCopies.Value,
                    ScaleMode = cmbScale.SelectedItem.ToString(),
                    Duplex = chkDuplex.Checked
                };
                var parsed = new Program.ParsedArgs { Action = "print", Path = path, Settings = settings };
                await Program.HandlePrint(parsed);
                MessageBox.Show("Job queued (check printer).", "AdvancedPrinter");
            };

            AllowDrop = true;
            DragEnter += (s, e) => { if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy; };
            DragDrop += (s, e) =>
            {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0) txtPath.Text = files[0];
            };
        }
    }
}
