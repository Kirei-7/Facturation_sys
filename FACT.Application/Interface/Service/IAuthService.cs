using FACT.Application.DTOs.Usuario;
using FACT.Application.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace FACT.Application.Interface.Service
{
    public interface IAuthService
    {
        Task<RespuestaLoginDto> LoginAsync(UsuarioLoginDto dto);
        Task<UsuarioDto> RegistrarUsuarioAsync(UsuarioRegistroDto dto);
        Task<RespuestaLoginDto> RefreshTokenAsync(string refreshToken);
    }
}
