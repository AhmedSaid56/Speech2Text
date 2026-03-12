using MigraDoc.DocumentObjectModel;

namespace Speech2TestBusinessLayer.Serveces.WordToPdfServices.Models
{
    public class clsWordParagraphModel
    {
        public string Text { get; set; }
        public bool IsBold { get; set; }
        public bool IsItalic { get; set; }
        public double FontSize { get; set; }
        public ParagraphAlignment Alignment { get; set; } = ParagraphAlignment.Left;

        public bool IsNumbered { get; set; }
        public int Number { get; set; }
    }
}
