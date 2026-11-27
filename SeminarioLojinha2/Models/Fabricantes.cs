using System.ComponentModel.DataAnnotations;

namespace SeminarioLojinha2.Models
{
    public class Fabricantes
    {
        [Key]
        public int FabricaId { get; set; }

        [Required(ErrorMessage = "O campo do nome é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo do nome deve ter no maximo 100 caracteres")]
        [Display(Name = "Nome do fabricante")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo do pais é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo do pais deve ter no maximo 100 caracteres")]
        [Display(Name = "Pais do fabricante")]
        public string? Pais { get; set; }

        public ICollection<Carros>? Carros { get; set; }
    }
}
