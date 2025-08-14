using System;
using System.IO;
using System.Drawing; // For Image class
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;

class Program
{
    static void Main()
    {
        Console.WriteLine("Image to PDF Converter (type 'exit' to quit)");

        while (true)
        {
            Console.Write("Enter image file path: ");
            string? inputPath = Console.ReadLine()?.Trim('"', ' ');

            if (string.IsNullOrWhiteSpace(inputPath))
            {
                Console.WriteLine("No input provided.");
                continue;
            }

            if (inputPath.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            ConvertImageToPdf(inputPath);
            Console.WriteLine();
        }
    }

    static void ConvertImageToPdf(string imagePath)
    {
        try
        {
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"❌ File not found: {imagePath}");
                return;
            }

            using (var img = Image.FromFile(imagePath))
            {
                double widthPt = img.Width;
                double heightPt = img.Height;

                var doc = new PdfDocument();
                var page = doc.AddPage();
                page.Width = widthPt;
                page.Height = heightPt;

                using (var gfx = XGraphics.FromPdfPage(page))
                {
                    using (var xImg = XImage.FromFile(imagePath))
                    {
                        gfx.DrawImage(xImg, 0, 0, widthPt, heightPt);
                    }
                }

                string pdfPath = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(imagePath)!,
                    System.IO.Path.GetFileNameWithoutExtension(imagePath) + ".pdf"
                );

                doc.Save(pdfPath);
                Console.WriteLine($"✅ PDF created: {pdfPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }
}
