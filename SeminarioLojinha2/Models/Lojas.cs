using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SeminarioLojinha2.Models
{
    public class Lojas
    {

        [Key]
        public int LojaId { get; set; }

        [Required(ErrorMessage = "O campo do Nome é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo do Nome deve ter no maximo 100 caracteres")]
        [DisplayName("Nome da loja")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo do CNPJ é obrigatorio.")]
        [StringLength(14, ErrorMessage = "O campo do titulo dever ter no maximo 14 caracteres.")]
        [DisplayName("CNPJ da loja")]
        public string? CNPJ { get; set; }

        
        [Required(ErrorMessage = "O campo do Cep é obrigatorio.")]
        [RegularExpression(@"^\d{8}", ErrorMessage = "O telefone dever um numero valido com oito digitos")]
        [DisplayName("Cep da loja")]
        public int? Cep { get; set; }

        [Required(ErrorMessage = "O campo do telefone é obrigatorio.")]
     
        [DisplayName("Telefone da loja")]
        [RegularExpression(@"^\d{9}", ErrorMessage = "O telefone dever um numero valido com nove digitos")]
        public int? Fone { get; set; }

        public ICollection<Funcionarios>? Funcionarios { get; set; }
    }
}
