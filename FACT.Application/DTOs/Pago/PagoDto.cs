using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.DTOs.Pago
{
    public class PagoDto
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = null!;
        public string Estado { get; set; } = null!;
        public DateOnly FechaPago { get; set; }

        public int? FacturaId { get; set; }
        public string? UsuarioId { get; set; }
        public string? NombreCompleto { get; set; }
        public decimal? TotalFactura { get; set; }
    }
}
