using FACT.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Repository
{
    public interface IUsuarioRepository
    {
        Task<ApplicationUser?> ObtenerPorIdAsync(string id);
        Task<IEnumerable<ApplicationUser>> ObtenerTodosAsync(int pagina, int tamano);
        Task<int> ContarAsync();
    }
}
