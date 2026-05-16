using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Domain.Entities
{
    public class Pago
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Moneda { get; set; } = "USD";
        public string Estado { get; set; } = "Pendiente";

        public int? FacturaId { get; set; }
        public Factura? Factura { get; set; }
        public DateOnly FechaPago { get; private set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
