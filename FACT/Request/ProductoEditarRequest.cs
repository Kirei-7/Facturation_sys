using System.ComponentModel.DataAnnotations;

namespace FACT.Api.Request
{
    public class ProductoEditarRequest
    {
        [Required(ErrorMessage = "El Nombre del producto es requerido.")]
        [MaxLength(40, ErrorMessage = "El Nombre del producto no puede exceder los 40 caracteres.")]
        public string NombreProducto { get; set; } = null!;


        [Required(ErrorMessage = "La descripción del producto es requerida.")]
        [MaxLength(40, ErrorMessage = "La descripción del producto no puede exceder los 500 caracteres.")]
        public string Descripcion { get; set; } = null!;

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio del producto debe ser mayor a cero.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock del producto debe ser mayor o igual a cero.")]
        public int Stock { get; set; }
    }
}
 