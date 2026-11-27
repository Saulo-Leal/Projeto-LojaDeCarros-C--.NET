using Microsoft.AspNetCore.Mvc;
using SeminarioLojinha2.Data; // Namespace do seu DbContext
using SeminarioLojinha2.Models;
using SeminarioLojinha2.serviço; // Namespace onde está o PdfService

namespace SeminarioLojinha2.Controllers
{
    public class PdfControllerFabricantes : Controller
    {
        private readonly PdfService _pdfService;
        private readonly ApplicationDbContext _context; // Seu DbContext

        // Injeção do PdfService e do DbContext
        public PdfControllerFabricantes(PdfService pdfService, ApplicationDbContext context)
        {
            _pdfService = pdfService;
            _context = context;
        }

        [HttpGet]
        public IActionResult GeneratePdf()
        {
            // Recupera os dados dos carros do banco de dados
            var fabricantes = _context.Fabricantes
                .Select(c => new
                {
                    c.Nome,
                    c.Pais,
                    
                })
                .ToList();

            // Converte os dados para o formato de string ou de tabela que será passado ao PDF
            string content = "\n\nTabela de Fabricantes:\n\n";
            foreach (var fabricante in fabricantes)
            {
                content += $"Nome: {fabricante.Nome}\n País: {fabricante.Pais}\n";
                content += "--------------------------------------\n"; // Linha de separação
            }

            // Gera o PDF usando o conteúdo
            byte[] pdfBytes = _pdfService.GeneratePdf(content);

            return File(pdfBytes, "application/pdf", "Tabela_Fabricantes.pdf");
        }
    }
}
