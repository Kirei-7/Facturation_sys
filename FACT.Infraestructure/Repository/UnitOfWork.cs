using FACT.Application.Interface.Repository;
using FACT.Infraestructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public IFacturaRepository Facturas { get; }

        public IProductoRepository Productos { get; }

        public UnitOfWork(ApplicationDbContext context, IFacturaRepository facturaRepository, IProductoRepository prodcutoRepository)
        {
            _context = context;
            Productos = prodcutoRepository;
            Facturas = facturaRepository;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
            await _transaction!.CommitAsync();
        }

        public async Task RollbackAsync()
        {
            await _transaction!.RollbackAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
