using System;
using System.Collections.Generic;

namespace FACT.Application.DTOs.Factura
{
    

    public class FacturaDto
    {
        public int Id { get; set; }
        public string UsuarioId { get; set; } = null!;
        public string Cliente { get; set; } = null!;
        public string DireccionEnvio { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Numero { get; set; } = null!;
        public decimal Total { get; set; }
        public string Estado { get; set; } = null!;
        public DateOnly FechaEmision { get; set; }

        public List<DetalleFacturaDto> Detalles { get; set; } = new List<DetalleFacturaDto> ();
    }
}
