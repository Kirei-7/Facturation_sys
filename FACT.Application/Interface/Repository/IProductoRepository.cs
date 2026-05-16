using FACT.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Repository
{
    public interface IProductoRepository
    {
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Producto>> ObtenerProductosAsync(int pagina, int tamano);
        Task<IEnumerable<Producto>> BuscarProductosAsync(string valor, int pagina, int tamano);
        Task<bool> ExisteNombreAsync(string nombre);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);


        Task CrearAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task CambiarEstadoAsync(Producto producto);
        Task MarcarComoModificadoAsync(Producto producto);
    }
}
