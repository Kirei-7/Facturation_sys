using AutoMapper;
using FACT.Application.DTOs.Factura;
using FACT.Application.DTOs.Pago;
using FACT.Application.DTOs.Producto;
using FACT.Application.DTOs.Usuario;
using FACT.Domain.Entities;


namespace FACT.Application.Mapping
{
    public class MappingProfile : Profile
    {
        #region Mapeo de Producto

        public MappingProfile()
        {
            CreateMap<Producto, ProductoDto>();
            CreateMap<ProductoCrearDto, Producto>();
            CreateMap<ProductoEditarDto, Producto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        #endregion

            #region Mapeo de Factura

            CreateMap<Factura, FacturaDto>();

            CreateMap<DetalleFactura, DetalleFacturaDto>();

            CreateMap<FacturaCrearDto, Factura>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UsuarioId, opt => opt.Ignore())
                .ForMember(dest => dest.Total, opt => opt.Ignore())
                .ForMember(dest => dest.Estado, opt => opt.Ignore())
                .ForMember(dest => dest.FechaEmision, opt => opt.Ignore())
                .ForMember(dest => dest.Detalles, opt => opt.Ignore());

            CreateMap<DetalleFacturaCrearDto, DetalleFactura>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.FacturaId, opt => opt.Ignore())
                .ForMember(dest => dest.NombreProducto, opt => opt.Ignore())
                .ForMember(dest => dest.PrecioUnitario, opt => opt.Ignore())
                .ForMember(dest => dest.SubTotal, opt => opt.Ignore());

            #endregion

            #region Mapeo de Pago

            CreateMap<Pago, PagoDto>()
                .ForMember(dest => dest.UsuarioId,
                    opt => opt.MapFrom(src => src.Factura != null ? src.Factura.UsuarioId : null))
                .ForMember(dest => dest.NombreCompleto,
                    opt => opt.MapFrom(src =>
                        src.Factura != null && src.Factura.Usuario != null
                            ? src.Factura.Usuario.NombreCompleto
                            : null))
                .ForMember(dest => dest.TotalFactura,
                    opt => opt.MapFrom(src => src.Factura != null ? src.Factura.Total : (decimal?)null));

            CreateMap<PagoCrearDto, Pago>()
                .ForMember(dest => dest.Factura, opt => opt.Ignore());

            #endregion

            #region Mapeo de Usuario

            CreateMap<ApplicationUser, UsuarioDto>()
                .ForMember(dest => dest.Rol, opt => opt.Ignore());

            CreateMap<UsuarioRegistroDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email));

            #endregion
        }
    }
}
