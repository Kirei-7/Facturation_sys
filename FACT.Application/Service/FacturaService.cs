using AutoMapper;
using FACT.Application.DTOs.Factura;
using FACT.Application.Interface.Repository;
using FACT.Application.Interface.Service;
using FACT.Domain.Entities;
using Microsoft.AspNetCore.Identity;


namespace FACT.Application.Service
{
    public class FacturaService : IFacturaService
    {
        private readonly IFacturaRepository _repository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FacturaService(IFacturaRepository repository, UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FacturaDto>> BuscarPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin, int pagina, int tamano)
        {
            if (fechaInicio > fechaFin)
                throw new ArgumentException("La fecha de inicio no puede ser mayor que la fecha final.");

            var registros = await _repository.BuscarPorFechaAsync(fechaInicio, fechaFin, pagina, tamano);
            if (registros == null)
                throw new KeyNotFoundException("No se encontraron pedidos en el rango de fechas especificado.");

            return _mapper.Map<IEnumerable<FacturaDto>>(registros);
        }

        public async Task<IEnumerable<FacturaDto>> BuscarPorUsuarioAsync(string usuarioId, int pagina, int tamano)
        {
            if (string.IsNullOrWhiteSpace(usuarioId))
                throw new ArgumentException("El ID del usuario no puede ser nulo.");

            var registros = await _repository.BuscarPorUsuarioAsync(usuarioId, pagina, tamano);

            return _mapper.Map<IEnumerable<FacturaDto>>(registros);
        }

        public async Task CambiarEstadoAsync(int id, string estado)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del pedido debe ser mayor a cero.");

            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null)
                throw new KeyNotFoundException("Registro no encontrado.");

            registro.Estado = estado;
            await _repository.CambiarEstadoAsync(registro);
        }

        public async Task<int> ContarAsync(string? filtro)
        {
            return await _repository.ContarAsync(filtro);
        }

        public async Task<int> ContarBusquedaPorFechaAsync(DateOnly fechaInicio, DateOnly fechaFin)
        {
            return await _repository.ContarBusquedaPorFechaAsync(fechaInicio, fechaFin);
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(string usuarioId)
        {
            return await _repository.ContarBusquedaPorUsuarioAsync(usuarioId);
        }

        public async Task<Factura> CrearAsync(FacturaCrearDto dto, string usuarioId)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "La factura no puede ser nula.");

            if (dto.Detalles == null || !dto.Detalles.Any())
                throw new ArgumentException("La factura debe contener al menos un detalle.", nameof(dto.Detalles));

            var usuario = await _userManager.FindByIdAsync(usuarioId);
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado.");

            if (dto.Detalles.GroupBy(d => d.ProductoId).Any(g => g.Count() > 1))
                throw new ArgumentException("No se permiten productos repetidos en el pedido.");

            var Factura = new Factura
            {
                UsuarioId = usuarioId,
                Cliente = dto.Cliente,
                Codigo = dto.Codigo,
                Estado = "Pendiente",
                Detalles = new List<DetalleFactura>()
            };

            foreach (var d in dto.Detalles)
            {
                var producto = await _unitOfWork.Productos.ObtenerPorIdAsync(d.ProductoId);
                if (producto == null)
                    throw new KeyNotFoundException($"Producto con ID {d.ProductoId} no existe.");

                if (producto.Stock < d.Cantidad)
                    throw new InvalidOperationException($"Stock insuficiente para {producto.NombreProducto}");

                // Crear el detalle del pedido
                var detalle = new DetalleFactura
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.NombreProducto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = producto.Precio,
                    SubTotal = d.Cantidad * producto.Precio
                };

                Factura.Detalles.Add(detalle);

                // Actualizar el stock del producto
                producto.Stock -= d.Cantidad;
                await _unitOfWork.Productos.MarcarComoModificadoAsync(producto);
            }

            // Calcular el total del pedido
            Factura.Total = Factura.Detalles.Sum(d => d.SubTotal);

            await _unitOfWork.Facturas.CrearAsync(Factura);
            await _unitOfWork.SaveChangesAsync();

            return Factura;
        }

        public async Task<IEnumerable<FacturaDto>> ObtenerFacturaAsync(string? filtro, int pagina, int tamano)
        {
            var registros = await _repository.ObtenerFacturasAsync(filtro, pagina, tamano);
            return _mapper.Map<IEnumerable<FacturaDto>>(registros);
        }

        public async Task<FacturaDto?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID de la factura debe ser mayor a cero.");

            var registro = await _repository.ObtenerPorIdAsync(id);

            return _mapper.Map<FacturaDto?>(registro);
        }


        
    }
}
