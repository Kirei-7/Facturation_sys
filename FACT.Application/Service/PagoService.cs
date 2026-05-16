using AutoMapper;
using FACT.Application.DTOs.Pago;
using FACT.Application.Interface.Repository;
using FACT.Application.Interface.Service;
using FACT.Domain.Entities;


namespace FACT.Application.Service
{
    public class PagoService : IPagoService
    {
        private readonly IPagoRepository _repository;
        private readonly IFacturaService _facturaService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PagoService(IPagoRepository repository, IFacturaService facturaService, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _facturaService = facturaService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<int> ContarAsync(string? cliente)
        {
            return await _repository.ContarAsync(cliente);
        }

        public async Task<PagoDto> CrearAsync(PagoCrearDto dto, string usuarioId)
        {
            if (dto == null)
                throw new ArgumentNullException("Los datos del pago son requeridos.");

            if (dto.Monto <= 0)
                throw new ArgumentException("El monto del pago debe ser mayor a cero.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Crear la factura
                var factura = await _facturaService.CrearAsync(dto.Factura, usuarioId);

                var totalFactura = factura.Detalles.Sum(p => p.SubTotal);
                if (dto.Monto < totalFactura)
                    throw new ArgumentException($"El pago no puede ser menor al total de la factura: '{totalFactura}'");

                // 2. Crear el pago
                var pago = new Pago
                {
                    Monto = dto.Monto,
                    Moneda = "USD",
                    Estado = "Aprobado",
                    FacturaId = factura.Id
                };

                await _repository.CrearAsync(pago);

                // 3. Confirmar todo en la base de datos
                await _unitOfWork.CommitAsync();

                // 4. Mapear
                var pagoDto = _mapper.Map<PagoDto>(pago);
                pagoDto.TotalFactura = factura.Total;
                pagoDto.UsuarioId = factura.UsuarioId;

                return pagoDto;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<PagoDto>> ObtenerPagosAsync(string? cliente, int pagina, int tamano)
        {
            var registros = await _repository.ObtenerPagosAsync(cliente, pagina, tamano);
            return _mapper.Map<IEnumerable<PagoDto>>(registros);
        }
    }
}
