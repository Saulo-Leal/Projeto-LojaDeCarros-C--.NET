using Microsoft.AspNetCore.Mvc;
using SeminarioLojinha2.Data; // Namespace do seu DbContext
using SeminarioLojinha2.serviço;

namespace SeminarioLojinha2.Controllers
{
    public class PdfControllerFuncionarios : Controller
    {
        private readonly PdfService _pdfService;
        private readonly ApplicationDbContext _context;

        // Injeção do PdfService e do DbContext
        public PdfControllerFuncionarios(PdfService pdfService, ApplicationDbContext context)
        {
            _pdfService = pdfService;
            _context = context;
        }

        [HttpGet]
        public IActionResult GeneratePdf()
        {
            // Recupera os dados dos funcionários do banco de dados
            var funcionarios = _context.Funcionarios
                .Select(f => new
                {
                    f.Nome,
                    f.Sexo,
                    f.Idade,
                    f.Cargo,
                    Loja = f.Lojas.Nome // Navegação para o nome da loja
                })
                .ToList();

            // Constrói o conteúdo do PDF
            string content = "Tabela de Funcionários:\n\n";
            foreach (var funcionario in funcionarios)
            {
                content += $"Nome: {funcionario.Nome}\n Sexo: {funcionario.Sexo}\n Idade: {funcionario.Idade}\n Cargo: {funcionario.Cargo}\n Loja: {funcionario.Loja}\n";
                content += "--------------------------------------\n"; // Linha de separação
            }

            // Gera o PDF usando o conteúdo
            byte[] pdfBytes = _pdfService.GeneratePdf(content);

            return File(pdfBytes, "application/pdf", "Tabela_Funcionarios.pdf");
        }
    }
}
