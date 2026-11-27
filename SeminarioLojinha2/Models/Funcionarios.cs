using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SeminarioLojinha2.Models
{
    public class Funcionarios
    {
        [Key]
        public int FuncId {  get; set; }

        [Required(ErrorMessage = "O campo do Nome é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo do Nome deve ter no maximo 100 caracteres")]
        [DisplayName("Nome do funcionario")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo do Sexo é obrigatorio")]
        [StringLength(1, ErrorMessage = "O campo do sexo deve ter no maximo 1 caracteres(F ou M)")]
        [DisplayName("Sexo do funcionario(F ou M)")]
        public string? Sexo { get; set; }

        [Required(ErrorMessage = "O campo Idade é obrigatorio")]
        
        [RegularExpression(@"^\d{1,3}$", ErrorMessage = "A Idade deve ser um numero valido com até 3 digitos")]
        [DisplayName("Idade do Funcionario")]
        public int? Idade { get; set; }

        [Required(ErrorMessage = "O campo do Cargo é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo do Cargo deve ter no maximo 100 caracteres")]
        [DisplayName("Cargo do funcionario")]
        public string? Cargo { get; set; }

        [ForeignKey("LojaId")]
        [Required(ErrorMessage = "O campo da Loja é obrigatorio")]
        [DisplayName("id da Loja")]
        public int? LojaId { get; set; }

        public Lojas? Lojas { get; set; }
    }
}
