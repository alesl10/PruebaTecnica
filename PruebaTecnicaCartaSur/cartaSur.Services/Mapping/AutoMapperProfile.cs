using AutoMapper;
using WebApplication1.Models.DTOs;
using WebApplication1.Models.Entities;

namespace WebApplication1.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            CreateMap<Venta, VentaDTO>()
                .ForMember(dest => dest.NombreCliente,
                   opt => opt.MapFrom(src => src.Cliente != null ? $"{src.Cliente.Nombre} {src.Cliente.Apellido}" : null))
                .ForMember(dest => dest.NombreEmpleado,
                   opt => opt.MapFrom(src => src.Empleado != null ? $"{src.Empleado.Nombre} {src.Empleado.Apellido}" : null))
                .ForMember(dest => dest.NombreSucursal,
                   opt => opt.MapFrom(src => src.Sucursal != null ? src.Sucursal.Nombre : null));

            CreateMap<Empleado, EmpleadoDTO>();
        }
    }
}
