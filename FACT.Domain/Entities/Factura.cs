using System;
using System.Collections.Generic;

namespace FACT.Domain.Entities
{
    public class Factura
    {
        public int Id { get; set; }
        public string UsuarioId { get; set; } = null!;
        public string Codigo { get; set; } = null!;
        public ApplicationUser? Usuario { get; set; }
        public string Cliente { get; set; } = null!;
        public decimal Total { get; set; }
        public DateOnly FechaEmision { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        // Estado de la factura (Emitida, Anulada, Pagada)
        public string Estado { get; set; } = "Emitida";

        // Relación con DetalleFactura
        public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();


    }

}
