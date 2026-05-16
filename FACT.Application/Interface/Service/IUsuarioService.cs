using FACT.Application.DTOs.Usuario;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Service
{
    public interface IUsuarioService
    {
        Task<UsuarioDto?> ObtenerPorIdAsync(string id);
        Task<IEnumerable<UsuarioDto>> ObtenerTodosAsync(int pagina, int tamano);
        Task<int> ContarAsync();
    }
}
