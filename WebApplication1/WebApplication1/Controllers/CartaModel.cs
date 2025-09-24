using System.ComponentModel.DataAnnotations;

namespace CartasPapaiNoelAPI.Models
{
    public class Endereco
    {
        [Required]
        public string Rua { get; set; }

        [Required]
        public string Numero { get; set; }

        [Required]
        public string Bairro { get; set; }

        [Required]
        public string Cidade { get; set; }

        [Required]
        public string Estado { get; set; }

        [Required]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "CEP inválido. Formato esperado: 00000-000")]
        public string CEP { get; set; }
    }

    public class CartaModel
    {
        [Required]
        [StringLength(255, MinimumLength = 3)]
        public string NomeCrianca { get; set; }

        [Required]
        public Endereco Endereco { get; set; }

        [Required]
        [Range(0, 14, ErrorMessage = "A idade deve ser menor que 15 anos.")]
        public int Idade { get; set; }

        [Required]
        [MaxLength(500)]
        public string TextoCarta { get; set; }
    }
}
