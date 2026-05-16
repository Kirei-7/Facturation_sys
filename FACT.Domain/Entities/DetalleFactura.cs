using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Domain.Entities
{
    public class DetalleFactura
    {
        public int Id { get; set; }

        public int FacturaId { get; set; }
        public Factura? Factura { get; set; }

        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;

        public string NombreProducto { get; set; } = null!;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
    }
}


