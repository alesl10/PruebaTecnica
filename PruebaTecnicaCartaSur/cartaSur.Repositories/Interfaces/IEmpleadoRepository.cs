using WebApplication1.Models.Entities;

namespace WebApplication1.Repositories.Interfaces
{
    public interface IEmpleadoRepository
    {
        Task<IEnumerable<Empleado>> ObtenerListaEmpleados();
    }
}
