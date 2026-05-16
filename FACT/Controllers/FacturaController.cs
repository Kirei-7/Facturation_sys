using FACT.Application.DTOs.Factura;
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
    public class FacturaController : ControllerBase
    {
        private readonly IFacturaService _service;

        public FacturaController(IFacturaService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> ObtenerTodos([FromQuery] string? filtro, [FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.ObtenerFacturaAsync(filtro, pagina, tamanio);
            var total = await _service.ContarAsync(filtro);

            return Ok(new RespuestaPaginada<FacturaDto>(registros, total, pagina, tamanio));
        }


        [HttpGet("buscar-por-fecha")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> BuscarPorFecha([FromQuery] DateOnly fechaInicio, [FromQuery] DateOnly fechafinal, [FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.BuscarPorFechaAsync(fechaInicio, fechafinal, pagina, tamanio);
            var total = await _service.ContarBusquedaPorFechaAsync(fechaInicio, fechafinal);

            return Ok(new RespuestaPaginada<FacturaDto>(registros, total, pagina, tamanio));
        }


        [HttpGet("mis-facturas")]
        [Authorize(Roles = "Admin, Cliente")]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> MisFacturas([FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized("Usuario no autenticado.");

            var registros = await _service.BuscarPorUsuarioAsync(usuarioId, pagina, tamanio);
            var total = await _service.ContarBusquedaPorUsuarioAsync(usuarioId);

            return Ok(new RespuestaPaginada<FacturaDto>(registros, total, pagina, tamanio));
        }


        [HttpGet("{id:int}", Name = "ObtenerFactura")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> ObtenerFactura(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            if (registro == null)
                return NotFound("Factura no encontrada.");

            return Ok(registro);
        }


        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CambiarEstado(int id, [FromQuery] string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return BadRequest("El estado es requerido.");

            await _service.CambiarEstadoAsync(id, estado);
            return NoContent();
        }
    }
}
