using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FACT.Application.DTOs.Factura
{
   

    public class FacturaCrearDto
    {
        [JsonIgnore]
         public string UsuarioId { get; set; } = null!;

        [Required(ErrorMessage = "El nombre del cliente es requerido.")]
        [MaxLength(75, ErrorMessage = "El nombre del cliente no debe exceder los 75 caracteres.")]
        public string Cliente { get; set; } = null!;

        [MaxLength(30, ErrorMessage = "El nombre del cliente no debe exceder los 30 caracteres.")]
        public string Codigo { get; set; } = null!;


        [Required(ErrorMessage = "Debe incluir al menos un producto.")]
        public List<DetalleFacturaCrearDto> Detalles { get; set; } = new List<DetalleFacturaCrearDto>();
    }
}
