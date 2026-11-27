using Microsoft.AspNetCore.Mvc;
using SeminarioLojinha2.Data; // Namespace do seu DbContext
using SeminarioLojinha2.serviço;

namespace SeminarioLojinha2.Controllers
{
    public class PdfControllerLojas : Controller
    {
        private readonly PdfService _pdfService;
        private readonly ApplicationDbContext _context;

        // Injeção do PdfService e do DbContext
        public PdfControllerLojas(PdfService pdfService, ApplicationDbContext context)
        {
            _pdfService = pdfService;
            _context = context;
        }

        [HttpGet]
        public IActionResult GeneratePdf()
        {
            // Recupera os dados das lojas do banco de dados
            var lojas = _context.Lojas
                .Select(l => new
                {
                    l.Nome,
                    l.CNPJ,
                    l.Cep,
                    l.Fone
                })
                .ToList();

            // Constrói o conteúdo do PDF
            string content = "Tabela de Lojas:\n\n";
            foreach (var loja in lojas)
            {
                content += $"Nome: {loja.Nome}\n CNPJ: {loja.CNPJ}\n CEP: {loja.Cep}\n Fone: {loja.Fone}\n";
                content += "--------------------------------------\n"; // Linha de separação
            }

            // Gera o PDF usando o conteúdo
            byte[] pdfBytes = _pdfService.GeneratePdf(content);

            return File(pdfBytes, "application/pdf", "Tabela_Lojas.pdf");
        }
    }
}
