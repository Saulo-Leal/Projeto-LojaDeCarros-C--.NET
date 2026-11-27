using Microsoft.AspNetCore.Mvc;
using SeminarioLojinha2.Data; // Namespace do seu DbContext
using SeminarioLojinha2.serviço; // Namespace onde está o PdfService

namespace SeminarioLojinha2.Controllers
{
    public class PdfControllerCarros : Controller
    {
        private readonly PdfService _pdfService;
        private readonly ApplicationDbContext _context; // Seu DbContext

        // Injeção do PdfService e do DbContext
        public PdfControllerCarros(PdfService pdfService, ApplicationDbContext context)
        {
            _pdfService = pdfService;
            _context = context;
        }

        [HttpGet]
        public IActionResult GeneratePdf()
        {
            // Recupera os dados dos carros do banco de dados
            var carros = _context.Carros
                .Select(c => new
                {
                    c.Vin,
                    c.Modelo,
                    c.Cor,
                    c.AnoFabricacao,
                    Fabricante = c.Fabricantes.Nome // Substitua por Fabricantes se for uma relação de navegação
                })
                .ToList();

            // Converte os dados para o formato de string ou de tabela que será passado ao PDF
            string content = "Tabela de Carros:\n\n";
            foreach (var carro in carros)
            {
                content += $"VIN: {carro.Vin}\n Modelo: {carro.Modelo}\n Cor: {carro.Cor}\n Ano: {carro.AnoFabricacao}\n Fabricante: {carro.Fabricante}\n";
                content += "--------------------------------------\n"; // Linha de separação
            }

            // Gera o PDF usando o conteúdo
            byte[] pdfBytes = _pdfService.GeneratePdf(content);

            return File(pdfBytes, "application/pdf", "Tabela_Carros.pdf");
        }
    }
}
