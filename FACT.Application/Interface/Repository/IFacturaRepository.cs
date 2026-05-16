using FACT.Application.DTOs.Factura;
using FACT.Domain.Entities;

namespace FACT.Application.Interface.Repository
{
    public interface IFacturaRepository
    {
        Task<Factura?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Factura>> ObtenerFacturasAsync(string? filtro, int pagina, int tamano);
        Task<IEnumerable<Factura>> BuscarPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin, int pagina, int tamano);
        Task<IEnumerable<Factura>> BuscarPorUsuarioAsync(string usuarioId, int pagina, int tamano);
        Task<int> ContarAsync(string? filtro);
        Task<int> ContarBusquedaPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin);
        Task<int> ContarBusquedaPorUsuarioAsync(string usuarioId);



        Task CambiarEstadoAsync(Factura factura);
        Task CrearAsync(Factura factura);
    }
}
