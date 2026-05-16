using FACT.Application.DTOs.Pago;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Service
{
    public interface IPagoService
    {
        Task<IEnumerable<PagoDto>> ObtenerPagosAsync(string? cliente, int pagina, int tamano);
        Task<int> ContarAsync(string? cliente);

        Task<PagoDto> CrearAsync(PagoCrearDto dto, string usuarioId);
    }
}
