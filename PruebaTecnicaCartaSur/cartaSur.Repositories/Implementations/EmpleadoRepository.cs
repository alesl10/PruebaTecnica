using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Models.Entities;
using WebApplication1.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Repositories.Implementations
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly MiDbContext _context;
        private readonly ILogger<EmpleadoRepository> _logger;

        public EmpleadoRepository(MiDbContext context, ILogger<EmpleadoRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Empleado>> ObtenerListaEmpleados()
        {
            try
            {
                _logger.LogInformation("Iniciando consulta para obtener la lista de empleados.");

                var empleados = await _context.Empleados.ToListAsync();

                _logger.LogInformation("Se obtuvieron {Cantidad} empleados de la base de datos.", empleados.Count);

                return empleados;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de empleados.");
                throw;
            }
        }
    }
}
