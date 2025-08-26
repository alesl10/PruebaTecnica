using WebApplication1.Models.Entities;

namespace WebApplication1.Repositories.Interfaces
{
    public interface IVentaRepository
    {
        Task<IEnumerable<Venta>> ListaVentas();
        Task<Venta?> VentaPorId(int id);
        Task<DateTime?> FechaConMasVentas();
    }
}
