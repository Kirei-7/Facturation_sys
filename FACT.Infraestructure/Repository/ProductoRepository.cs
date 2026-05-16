using FACT.Application.Interface.Repository;
using FACT.Domain.Entities;
using FACT.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FACT.Infraestructure.Repository
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Producto>> BuscarProductosAsync(string valor, int pagina, int tamano)
        {
            var query = _context.Productos
                .AsNoTracking()
                .Where(p => p.Estado == "Activo")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(valor)) 
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(p =>
                p.NombreProducto.Contains(busqueda) ||
                p.Descripcion.Contains(busqueda));
            }

            return await _context.Productos
                .OrderBy(p => p.NombreProducto) 
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public Task CambiarEstadoAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            return _context.SaveChangesAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Productos
               .CountAsync(p => p.Estado == "Activo");
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var query = _context.Productos
                .AsNoTracking()
                .Where(p => p.Estado == "Activo");

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(p =>
                    p.NombreProducto.Contains(busqueda) ||
                    p.Descripcion.Contains(busqueda));
            }

            return await query.CountAsync();
        }

        public async Task CrearAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExisteNombreAsync(string nombre)
        {
            var nombreNormalizado = nombre.Trim().ToLower();

            return _context.Productos
                .AnyAsync(p => p.NombreProducto.ToLower() == nombreNormalizado);
        }

        public Task MarcarComoModificadoAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            return Task.CompletedTask;
        }
        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Producto>> ObtenerProductosAsync(int pagina, int tamano)
        {
            return await _context.Productos
                .AsNoTracking()
                .Where(p => p.Estado == "Activo")
                .OrderBy(p => p.NombreProducto)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }
    }
}
