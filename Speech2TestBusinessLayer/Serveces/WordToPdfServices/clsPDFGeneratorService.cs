using MigraDoc.DocumentObjectModel;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Speech2TestBusinessLayer.Serveces.WordToPdfServices.Models;

namespace Speech2TestBusinessLayer.Serveces.WordToPdfServices
{
    public class clsPDFGeneratorService
    {

        private static string GetUniqueFilePath(string originalPath)
        {
            string directory = Path.GetDirectoryName(originalPath);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalPath);
            string extension = Path.GetExtension(originalPath);

            string newPath = originalPath;
            int count = 1;

            while (File.Exists(newPath))
            {
                newPath = Path.Combine(directory, $"{fileNameWithoutExt} ({count}){extension}");
                count++;
            }

            return newPath;
        }

        public static Task ConvertWordModelToPdfAsync(clsWordDocumentModel model, string outputPath)
        {
            return Task.Run(() =>
            {
                QuestPDF.Settings.License = LicenseType.Community;

                var fontPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Fonts",
                    "Cairo-Regular.ttf.ttf"
                );

                if (!File.Exists(fontPath))
                    throw new FileNotFoundException("Font not found: " + fontPath);

                outputPath = GetUniqueFilePath(outputPath);

                using (var fontStream = File.OpenRead(fontPath))
                {
                    FontManager.RegisterFont(fontStream);

                    QuestPDF.Fluent.Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);

                            page.DefaultTextStyle(x =>
                                x.FontFamily("Cairo").FontSize(12)
                            );

                            page.Content().Column(col =>
                            {
                                foreach (var paragraph in model.Paragraphs)
                                {
                                    col.Item().Element(e =>
                                    {

                                        bool hasArabic = paragraph.Text.Any(c => c >= 0x0600 && c <= 0x06FF);
                                        bool hasNumber = paragraph.IsNumbered;

                                        string finalText;

                                        if (hasArabic)
                                        {
                                            if (paragraph.Number > 0)
                                            {
                                                finalText = "\u202B" + $"{paragraph.Number}. {paragraph.Text.TrimStart()}";
                                            }
                                            else
                                            {
                                                finalText = "\u202B" + paragraph.Text.TrimStart(); // Only Arabic text. RTL
                                            }
                                        }
                                        else if (hasNumber)
                                        {
                                            if (paragraph.Number > 0)
                                                finalText = $"{paragraph.Number}. {paragraph.Text}";
                                            else
                                                finalText = paragraph.Text;
                                        }
                                        else
                                        {
                                            finalText = paragraph.Text;
                                        }

                                        e.Text(text =>
                                        {
                                            var span = text.Span(finalText)
                                                           .FontFamily("Cairo")
                                                           .FontSize((float)paragraph.FontSize);

                                            if (paragraph.IsBold) span.Bold();
                                            if (paragraph.IsItalic) span.Italic();

                                            if (hasArabic)
                                                text.AlignRight();
                                            else
                                            {
                                                switch (paragraph.Alignment)
                                                {
                                                    case ParagraphAlignment.Center: text.AlignCenter(); break;
                                                    case ParagraphAlignment.Right: text.AlignRight(); break;
                                                    case ParagraphAlignment.Justify: text.Justify(); break;
                                                    default: text.AlignLeft(); break;
                                                }
                                            }
                                        });
                                    });

                                }
                            });

                            page.Footer()
                                .AlignCenter()
                                .Text(x =>
                                {
                                    x.Span("Page ");
                                    x.CurrentPageNumber();
                                    x.Span(" / ");
                                    x.TotalPages();
                                });
                        });
                    })
                    .GeneratePdf(outputPath);
                }
            });
        }

    }
}