using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FACT.Application.DTOs.Factura
{
    public class DetalleFacturaCrearDto
    {
        [Required(ErrorMessage = "El ID del producto es requerido.")]
        public int ProductoId { get; set; }


        [Required(ErrorMessage = "La cantidad es requeridao.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser un número entero mayor a cero.")]
        public int Cantidad { get; set; }
    }
}
