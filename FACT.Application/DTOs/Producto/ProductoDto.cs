
namespace FACT.Application.DTOs.Producto
{
    public class ProductoDto
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}

