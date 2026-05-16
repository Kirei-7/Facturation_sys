using AutoMapper;
using FACT.Application.DTOs.Factura;
using FACT.Application.Interface.Service;
using FACT.Application.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FACT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturaController : ControllerBase
    {
        private readonly IFacturaService _service;
        private readonly IMapper _mapper;

        public FacturaController(IFacturaService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.ObtenerFacturasAsync(pagina, tamanio);
            var total = await _service.ContarAsync();
            return Ok(new RespuestaPaginada<FacturaDto>(registros, total, pagina, tamanio));
        }

        [HttpGet("buscar")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.BuscarFacturasAsync(valor, pagina, tamanio);
            var total = await _service.ContarBusquedaAsync(valor);
            return Ok(new RespuestaPaginada<FacturaDto>(registros, total, pagina, tamanio));
        }

        [HttpGet("{id:int}", Name = "ObtenerFactura")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<FacturaDto>> ObtenerFactura(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            return Ok(registro);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<FacturaDto>> Crear([FromBody] FacturaCrearDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var registroCreado = await _service.CrearAsync(request);
            return CreatedAtRoute("ObtenerFactura", new { id = registroCreado.Id }, registroCreado);
        }
    }
}
