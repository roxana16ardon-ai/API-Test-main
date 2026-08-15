using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_Test.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del producto.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre precisa tener una longitud de 2 a 100 caracteres.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "El campo de precio no puede estar vacío.")]
        [Range(0.01, 999999.99, ErrorMessage = "El valor del precio tiene que ser superior a cero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "La cantidad en stock es un dato requerido.")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock admitido no acepta números negativos.")]
        public int Stock { get; set; }
    }
}