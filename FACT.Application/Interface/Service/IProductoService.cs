using FACT.Application.DTOs.Producto;

namespace FACT.Application.Interface.Service
{
    public interface IProductoService
    {
        Task<ProductoDto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<ProductoDto>> ObtenerProductoDtosAsync(int pagina, int tamano);
        Task<IEnumerable<ProductoDto>> BuscarProductoDtosAsync(string valor, int pagina, int tamano);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);


        Task<ProductoDto> CrearAsync(ProductoCrearDto dto);
        Task<ProductoDto> ActualizarAsync(int id, ProductoEditarDto dto);
        Task CambiarEstadoAsync(int id, string disponible);
    }
}
