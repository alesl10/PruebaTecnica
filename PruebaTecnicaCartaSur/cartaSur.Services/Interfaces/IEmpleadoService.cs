using WebApplication1.Models.DTOs;

namespace WebApplication1.Services.Interfaces
{
    public interface IEmpleadoService
    {
        Task<IEnumerable<EmpleadoDTO>> ObtenerListaEmpleados();
    }
}
