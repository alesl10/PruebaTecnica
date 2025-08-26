using WebApplication1.Models;
using WebApplication1.Models.Entities;
using WebApplication1.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Repositories.Implementations
{
    public class VentaRepository : IVentaRepository
    {
        private readonly MiDbContext _context;
        private readonly ILogger<VentaRepository> _logger;

        public VentaRepository(MiDbContext context, ILogger<VentaRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DateTime?> FechaConMasVentas()
        {
            try
            {
                _logger.LogDebug("Ejecutando consulta: FechaConMasVentas");

                var result = await _context.Ventas
                    .GroupBy(v => v.FechaVenta)
                    .Select(g => new { Fecha = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogInformation("No se encontraron ventas en la BD.");
                    return null;
                }

                _logger.LogInformation("La fecha con más ventas es {Fecha}, con {Cantidad} ventas.", result.Fecha, result.Count);
                return result.Fecha;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular FechaConMasVentas");
                throw;
            }
        }

        public async Task<IEnumerable<Venta>> ListaVentas()
        {
            try
            {
                _logger.LogDebug("Consultando listado de todas las ventas...");

                var ventas = await _context.Ventas
                    .Include(v => v.Cliente)
                    .Include(v => v.Empleado)
                    .Include(v => v.Sucursal)
                    .Include(v => v.VentaProductos)
                    .ToListAsync();

                _logger.LogInformation("Se recuperaron {Cantidad} ventas.", ventas.Count);
                return ventas;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener listado de ventas");
                throw;
            }
        }

        public async Task<Venta?> VentaPorId(int id)
        {
            try
            {
                _logger.LogDebug("Consultando venta con Id {IdVenta}", id);

                var venta = await _context.Ventas
                    .Include(v => v.Cliente)
                    .Include(v => v.Empleado)
                    .Include(v => v.Sucursal)
                    .Include(v => v.VentaProductos)
                    .FirstOrDefaultAsync(v => v.IdVenta == id);

                if (venta == null)
                {
                    _logger.LogWarning("No se encontró la venta con Id {IdVenta}", id);
                }
                else
                {
                    _logger.LogInformation("Venta encontrada: Id {IdVenta}, Fecha {Fecha}", venta.IdVenta, venta.FechaVenta);
                }

                return venta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener venta por Id {IdVenta}", id);
                throw;
            }
        }
    }
}
