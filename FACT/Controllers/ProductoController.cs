using AutoMapper;
using FACT.Api.Request;
using FACT.Application.DTOs.Producto;
using FACT.Application.Interface.Service;
using FACT.Application.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FACT.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _service;
        private readonly IMapper _mapper;

        public ProductoController(IProductoService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> ObtenerTodos([FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.ObtenerProductoDtosAsync(pagina, tamanio);
            var total = await _service.ContarAsync();
            return Ok(new RespuestaPaginada<ProductoDto>(registros, total, pagina, tamanio));
        }


        [HttpGet("buscar")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> Buscar([FromQuery] string valor, [FromQuery] int pagina = 1, [FromQuery] int tamanio = 10)
        {
            var registros = await _service.BuscarProductoDtosAsync(valor, pagina, tamanio);
            var total = await _service.ContarBusquedaAsync(valor);
            return Ok(new RespuestaPaginada<ProductoDto>(registros, total, pagina, tamanio));
        }


        [HttpGet("{id:int}", Name = "ObtenerProducto")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> ObtenerProducto(int id)
        {
            var registro = await _service.ObtenerPorIdAsync(id);
            return Ok(registro);
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductoDto>> Crear([FromForm] ProductoCrearRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var dato = new ProductoCrearDto
            {
                NombreProducto = request.NombreProducto,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Stock = request.Stock
            };

            var registroCreado = await _service.CrearAsync(dato);
            return CreatedAtRoute("ObtenerProducto", new { id = registroCreado.Id }, registroCreado);
        }


        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ProductoDto>> Editar(int id, [FromForm] ProductoEditarRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var dato = new ProductoEditarDto
            {
                NombreProducto = request.NombreProducto,
                Descripcion = request.Descripcion,
                Precio = request.Precio,
                Stock = request.Stock
            };

            var registroActualizado = await _service.ActualizarAsync(id, dato);
            return Ok(registroActualizado);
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
