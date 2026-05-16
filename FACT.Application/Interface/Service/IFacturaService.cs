using FACT.Application.DTOs.Factura;
using FACT.Domain.Entities;

namespace FACT.Application.Interface.Service
{
    public interface IFacturaService
    {
        Task<FacturaDto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<FacturaDto>> ObtenerFacturaAsync(string? filtro, int pagina, int tamano);
        Task<IEnumerable<FacturaDto>> BuscarPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin, int pagina, int tamano);
        Task<IEnumerable<FacturaDto>> BuscarPorUsuarioAsync(string usuarioId, int pagina, int tamano);
        Task<int> ContarAsync(string? filtro);
        Task<int> ContarBusquedaPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin);
        Task<int> ContarBusquedaPorUsuarioAsync(string usuarioId);

        Task<Factura> CrearAsync(FacturaCrearDto dto, string usuarioId);
        Task CambiarEstadoAsync(int id, string estado);
    }
}
