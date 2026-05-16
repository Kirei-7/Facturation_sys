
namespace FACT.Application.Interface.Repository
{
    public interface IUnitOfWork
    {
        IFacturaRepository Facturas { get; }
        IProductoRepository Productos { get; }

        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        Task<int> SaveChangesAsync();
    }
}
