using FACT.Application.DTOs.Pago;
using FACT.Application.Interface.Service;
using FACT.Application.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FACT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
        private readonly IPagoService _service;

        public PagoController(IPagoService service)
        {
            _service = service;
        }


        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<PagoDto>>> ObtenerTodos([FromQuery] string? cliente, [FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.ObtenerPagosAsync(cliente, pagina, tamanio);
            var total = await _service.ContarAsync(cliente);

            return Ok(new RespuestaPaginada<PagoDto>(registros, total, pagina, tamanio));
        }


        [HttpPost("generar-pago")]
        [Authorize(Roles = "Cliente, Admin")]
        public async Task<ActionResult<PagoDto>> GenerarPago([FromBody] PagoCrearDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized("Usuario no autenticado.");

            var registroCreado = await _service.CrearAsync(dto, usuarioId);

            return Ok(registroCreado);
        }
    }
}
