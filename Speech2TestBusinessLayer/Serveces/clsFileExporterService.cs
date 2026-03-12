using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using OpenXmlParagraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using OpenXmlRun = DocumentFormat.OpenXml.Wordprocessing.Run;
using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;
using Speech2TestBusinessLayer.Serveces.WordToPdfServices;

namespace Speech2TestBusinessLayer.Serveces
{
    public static class clsFileExporter
    {

        /// <summary>
        /// Creates a TXT file and writes the provided text into it.
        /// </summary>
        /// <param name="text">The text content to write.</param>
        /// <param name="filePath">The full path where the file will be saved.</param>
        public static void CreateTxtFile(string text, string filePath)
        {
            File.WriteAllText(filePath, text, Encoding.UTF8);
        }

        /// <summary>
        /// Creates a DOCX file and writes the provided text into it.
        /// </summary>
        /// <param name="text">The text content to write.</param>
        /// <param name="filePath">The full path where the file will be saved.</param>
        public static void CreateDocFile(string text, string filePath, bool isRtl = false)
        {

            using (WordprocessingDocument wordDocument =
                WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart = wordDocument.AddMainDocumentPart();

                mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
                Body body = new Body();

                string[] lines = text.Split('\n');

                foreach (var line in lines)
                {
                    ParagraphProperties paragraphProperties = new ParagraphProperties();

                    if (isRtl)
                    {
                        paragraphProperties.BiDi = new BiDi(); 
                        paragraphProperties.Justification = new Justification() { Val = JustificationValues.Right };
                    }
                    else
                    {
                        paragraphProperties.Justification = new Justification() { Val = JustificationValues.Left };
                    }

                    OpenXmlParagraph paragraph = new OpenXmlParagraph(paragraphProperties);
                    paragraph.Append(new OpenXmlRun(new OpenXmlText(line)));

                    body.Append(paragraph);
                }

                mainPart.Document.Append(body);
                mainPart.Document.Save();
            }
        }

        /// <summary>
        /// Creates a PDF file and writes the provided text into it.
        /// </summary>
        /// <param name="text">The text content to write.</param>
        /// <param name="PDFfilePath">The full path where the file will be saved.</param>
        public static async Task CreatePdfFile(string text, string PDFfilePath, bool isRtl = false)
        {
            string tempFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TempExports");
            if (!Directory.Exists(tempFolder))
                Directory.CreateDirectory(tempFolder);

            string docFilePath = Path.Combine(tempFolder, "TempWord_" + Guid.NewGuid() + ".docx");

            CreateDocFile(text, docFilePath, isRtl);

            var model = await clsWordReaderService.ReadWordFileAsync(docFilePath);

            await clsPDFGeneratorService.ConvertWordModelToPdfAsync(model, PDFfilePath);

            clsFileHelperServices.DeleteFile(docFilePath);
        }
    }
}
