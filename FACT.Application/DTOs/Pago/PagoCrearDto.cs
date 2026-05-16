using FACT.Application.DTOs.Factura;
using System.ComponentModel.DataAnnotations;

namespace FACT.Application.DTOs.Pago
{
    public class PagoCrearDto
    {
        [Required]
        public decimal Monto { get; set; }


        [Required]
        public FacturaCrearDto Factura { get; set; } = null!;
    }
}
