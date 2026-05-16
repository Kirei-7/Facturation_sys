using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Estado { get; set; } = "Activo";
        public DateOnly FechaRegistro { get; private set; } = DateOnly.FromDateTime(DateTime.Now);

        // Relación con DetalleFactura
        public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();

    }
}
