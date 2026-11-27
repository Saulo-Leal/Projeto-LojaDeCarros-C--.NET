using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SeminarioLojinha2.Models
{
    public class Carros
    {
        [Key]
        public int CarroId { get; set; }

        [Required(ErrorMessage = "O campo do VIN é obrigatorio.")]
        [StringLength(17, ErrorMessage = "O campo do titulo dever ter no maximo 17 caracteres.")]
        [DisplayName("VIN do carro")]
        public string? Vin { get; set; }

        [Required(ErrorMessage = "O campo do modelo é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo do autor deve ter no maximo 100 caracteres")]
        [DisplayName("modelo do carro")]
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "O campo da cor é obrigatorio")]
        [StringLength(100, ErrorMessage = "O campo da cor deve ter no maximo 100 caracteres")]
        public string? Cor { get; set; }

        [Required(ErrorMessage = "O campo Ano de Fabricação é obrigatorio")]
        //[StringLength(4, erroMessage =" ocampo de publicaçao deve ter no maximo 4 caracteres")]
        [Range(1980, 2024, ErrorMessage = "O ano de Fabricação deve estar entre 1980 e 2024")]
        [RegularExpression(@"^\d{4}", ErrorMessage = "O ano de publicaçao dever um ano valido com quatro digitos")]
        [DisplayName("Ano de Fabricação")]
        public int? AnoFabricacao { get; set; }

        // Propriedade para a chave estrangeira

        [ForeignKey("FabricaId")]
        [Required(ErrorMessage = "O campo do fabricante é obrigatorio")]
        [DisplayName("id do fabricante")]
        public int? FabricaId { get; set; } // atributo que representa FK

        public Fabricantes? Fabricantes { get; set; } // atributo de navegaçao 


    }
}
