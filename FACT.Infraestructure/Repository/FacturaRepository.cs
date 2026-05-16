using FACT.Application.Interface.Repository;
using FACT.Domain.Entities;
using FACT.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FACT.Infraestructure.Repository
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly ApplicationDbContext _context;

        public FacturaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Factura>> BuscarPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin, int pagina, int tamano)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Where(p => p.FechaEmision >= fechaInicio && p.FechaEmision <= fechaFin)
                .Include(p => p.Detalles)
                .OrderByDescending(p => p.FechaEmision)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<IEnumerable<Factura>> BuscarPorUsuarioAsync(string usuarioId, int pagina, int tamano)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Where(p => p.UsuarioId == usuarioId)
                .Include(p => p.Detalles)
                .OrderByDescending(p => p.FechaEmision)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public Task CambiarEstadoAsync(Factura factura)
        {
            _context.Facturas.Update(factura);
            return Task.CompletedTask;
        }

        public async Task<int> ContarAsync(string? filtro)
        {
            var query = _context.Facturas.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                var busqueda = filtro.Trim().ToLower();

                query = query.Where(p =>
                    EF.Functions.ILike(p.Cliente, $"%{busqueda}%"));
            }

            return await query.CountAsync();
        }

        public async Task<int> ContarBusquedaPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Where(p => p.FechaEmision >= fechaInicio && p.FechaEmision <= fechaFin)
                .CountAsync();  
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(string usuarioId)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Where(p => p.UsuarioId == usuarioId)
                .CountAsync();
        }

        public async Task CrearAsync(Factura factura)
        {
            await _context.Facturas.AddAsync(factura);
        }

        public async Task<IEnumerable<Factura>> ObtenerFacturasAsync(string? filtro, int pagina, int tamano)
        {
            var query = _context.Facturas
                .AsNoTracking()
                .Include(p => p.Detalles)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                var busqueda = filtro.Trim().ToLower();

                query = query.Where(p =>
                    EF.Functions.ILike(p.Cliente, $"%{busqueda}%"));
            }

            query = query
                .OrderBy(p =>
                         p.Estado == "Pendiente" ? 1 :
                         p.Estado == "Entregado" ? 2 :
                         p.Estado == "Cancelado" ? 3 : 4)
                .ThenByDescending(p => p.FechaEmision);

            return await query
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<Factura?> ObtenerPorIdAsync(int id)
        {
            return await _context.Facturas
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
