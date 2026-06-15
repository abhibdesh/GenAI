using GenAI.Interfaces;
using UglyToad.PdfPig;

public class PdfTextExtractor : IPdfTextExtractor
{
    public string ExtractText(string filePath)
    {
        using var document = PdfDocument.Open(filePath);

        var text = string.Empty;

        foreach (var page in document.GetPages())
        {
            text += page.Text + "\n";
        }

        return text;
    }
}