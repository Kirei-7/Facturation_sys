using FACT.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Repository
{
    public interface IPagoRepository
    {
        Task<Pago?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Pago>> ObtenerPagosAsync(string? cliente, int pagina, int tamano);
        Task<int> ContarAsync(string? cliente);


        Task CrearAsync(Pago pago);
    }
}
