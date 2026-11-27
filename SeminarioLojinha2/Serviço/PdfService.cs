using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.IO;


namespace SeminarioLojinha2.serviço
{
    

    public class PdfService
    {
        public byte[] GeneratePdf(string content)
        {
            // Crie um fluxo de memória para armazenar o PDF temporariamente
            using (MemoryStream ms = new MemoryStream())
            {
                // Crie um PDF Writer para gravar no fluxo
                using (PdfWriter writer = new PdfWriter(ms))
                {
                    // Inicie o PDF
                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        Document document = new Document(pdf);
                        document.Add(new Paragraph(content));
                    }
                }
                return ms.ToArray(); // Retorna o PDF como array de bytes
            }
        }
    }
}
