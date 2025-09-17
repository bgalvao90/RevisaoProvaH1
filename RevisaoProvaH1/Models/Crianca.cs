using System.ComponentModel.DataAnnotations;
using RevisaoProvaH1.Validations;

namespace RevisaoProvaH1.Models
{
    public class Crianca
    {
        [MaxLength(255), MinLength(3)]
        public string Nome { get; set; }
        public string Rua { get; set; }
        public int Numero { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        [StringLength(9)]
        public string CEP { get; set; }
        [IdadeValidationsAttributte]
        public int Idade { get; set; }
        [StringLength(500)]
        public string TextoCarta { get; set; }
    }
}
