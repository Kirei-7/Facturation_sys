using AutoMapper;
using FACT.Application.DTOs.Producto;
using FACT.Application.Interface.Repository;
using FACT.Application.Interface.Service;
using FACT.Domain.Entities;


namespace FACT.Application.Service
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;
        private readonly IMapper _mapper;

        public ProductoService(IProductoRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductoDto> ActualizarAsync(int id, ProductoEditarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new InvalidOperationException("Registro no encontrado.");

            if (await _repository.ExisteNombreAsync(dto.NombreProducto))
                throw new InvalidOperationException("Ya existe un producto con el mismo nombre.");


            _mapper.Map(dto, registro);

            try
            {
                await _repository.ActualizarAsync(registro);


                return _mapper.Map<ProductoDto>(registro);
            }
            catch
            {

                throw;
            }
        }

        public async Task<IEnumerable<ProductoDto>> BuscarProductoDtosAsync(string valor, int pagina, int tamano)
        {
            var registros = await _repository
                .BuscarProductosAsync(valor, pagina, tamano);

            return _mapper.Map<IEnumerable<ProductoDto>>(registros);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser mayor que cero.", nameof(id));

            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new KeyNotFoundException("Registro no encontrado.");

            registro.Estado = estado;
            await _repository.CambiarEstadoAsync(registro);
        }

        public async Task<int> ContarAsync()
        {
            return await _repository.ContarAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            return await _repository.ContarBusquedaAsync(valor);
        }


        public async Task<ProductoDto> CrearAsync(ProductoCrearDto dto)
        {

            var registro = _mapper.Map<Producto>(dto);

            try
            {
                await _repository.CrearAsync(registro);
                return _mapper.Map<ProductoDto>(registro);
            }
            catch
            {
                throw;
            }
        }

        public async Task<ProductoDto?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser mayor que cero.", nameof(id));

            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new KeyNotFoundException("Registro no encontrado.");

            return _mapper.Map<ProductoDto>(registro);
        }

        public async Task<IEnumerable<ProductoDto>> ObtenerProductoDtosAsync(int pagina, int tamano)
        {
            var registros = await _repository.ObtenerProductosAsync(pagina, tamano);
            return _mapper.Map<IEnumerable<ProductoDto>>(registros);
        }
    }
}
