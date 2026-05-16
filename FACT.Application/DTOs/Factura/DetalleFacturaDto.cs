using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.DTOs.Factura
{
    public class DetalleFacturaDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SubTotal { get; set; }
    }
}
