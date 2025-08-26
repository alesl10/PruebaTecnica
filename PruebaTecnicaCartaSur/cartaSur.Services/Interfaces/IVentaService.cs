using WebApplication1.Models.DTOs;
using WebApplication1.Models.Entities;

namespace WebApplication1.Services.Interfaces
{
    public interface IVentaService
    {
        Task<FechaMasVentasDTO> ObtenerFechaConMasVentas();
        Task<IEnumerable<VentaDTO>> ObtenerListaVentas();
        Task<VentaDTO?> ObtenerVentaPorId(int id);
    }
}
