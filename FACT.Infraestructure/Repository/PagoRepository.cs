using FACT.Application.Interface.Repository;
using FACT.Domain.Entities;
using FACT.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Infraestructure.Repository
{
    public class PagoRepository : IPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public PagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> ContarAsync(string? cliente)
        {
            var query = _context.Pagos
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(cliente))
            {
                var busqueda = cliente.Trim();

                query = query.Where(f =>
                    EF.Functions.ILike(f.Factura!.Cliente, $"%{busqueda}%"));
            }

            return await query.CountAsync();
        }

        public async Task CrearAsync(Pago pago)
        {
            await _context.AddAsync(pago);
        }

        public async Task<IEnumerable<Pago>> ObtenerPagosAsync(string? cliente, int pagina, int tamano)
        {
            var query = _context.Pagos
                .AsNoTracking()
                .Include(f => f.Factura)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(cliente))
            {
                var busqueda = cliente.Trim();

                query = query.Where(f =>
                    EF.Functions.ILike(f.Factura!.Cliente, $"%{busqueda}%"));
            }

            return await query
                .OrderByDescending(f => f.FechaPago)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<Pago?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pagos.FindAsync(id);
        }
    }
}
