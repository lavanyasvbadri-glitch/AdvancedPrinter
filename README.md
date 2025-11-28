# AdvancedPrinter - Ready-to-Build Project

This repository contains a complete .NET 8 WinForms + CLI project that prints PDFs, images and text files.
It includes a placeholder MuPDF wrapper; you must add MuPDF.NET (or Pdfium) and native binaries to enable real PDF rendering.

## What I included
- Full C# project source (AdvancedPrinter)
- `MuPdfWrapper.cs` (placeholder) — replace with actual MuPDF.NET implementation
- Build script and guidance below

## Build (local)
1. Install .NET 8 SDK.
2. Open the folder in Visual Studio or run:
   ```
   dotnet restore
   dotnet build -c Release
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false
   ```
   This will produce the executable under `bin\Release\net8.0-windows\win-x64\publish`.

## Wire MuPDF.NET (recommended)
- Obtain MuPDF.NET binding (NuGet or from Artifex).
- Obtain native MuPDF runtime DLLs for win-x64 and place them in `runtimes\win-x64\native\` or next to the EXE.
- Replace the placeholder `MuPdfWrapper.Open` and `RenderPageToBitmap` with actual MuPDF.NET API calls.
- Example pseudo-code (consult MuPDF.NET docs):
  ```csharp
  var ctx = new MuPdf.Context();
  var doc = ctx.OpenDocument(path);
  var page = doc.LoadPage(index);
  var pix = page.RenderToBitmap(dpiX, dpiY);
  return pix.ToBitmap();
  ```

## CI: GitHub Actions (optional)
- Use the provided `.github/workflows/build.yml` to automatically produce a self-contained artifact when pushed.

## If you want, I can:
- Provide exact MuPDF.NET implementation code (I will need to know which MuPDF.NET package you will use).
- Provide a Pdfium-based alternative and exactly how to bundle `pdfium.dll`.
- Generate an installer script (Inno Setup) and registry `.reg` for the Print verb.

Reply 'build exe' if you want me to generate a GitHub Actions workflow artifact-ready build and a .zip you can download (I will include placeholders for native DLLs — you'll still need to add those native files).
