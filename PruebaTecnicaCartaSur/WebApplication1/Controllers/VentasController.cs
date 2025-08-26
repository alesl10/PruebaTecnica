using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.Entities;
using WebApplication1.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;
        private readonly ILogger<VentasController> _logger;

        public VentasController(IVentaService ventaService, ILogger<VentasController> logger)
        {
            _ventaService = ventaService;
            _logger = logger;
        }

        [HttpGet("fecha-mas-ventas")]
        public async Task<ActionResult<DateTime?>> FechaConMasVentas()
        {
            try
            {
                _logger.LogInformation("Solicitud recibida: obtener fecha con más ventas.");

                var resultado = await _ventaService.ObtenerFechaConMasVentas();

                if (resultado.Fecha == null)
                {
                    _logger.LogWarning("No se encontraron ventas registradas.");
                    return Ok(resultado);
                }

                _logger.LogInformation("Fecha con más ventas obtenida correctamente: {Fecha}", resultado.Fecha);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en el endpoint FechaConMasVentas");
                return StatusCode(500, "Ocurrió un error interno en el servidor.");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venta>>> ListaVentas()
        {
            try
            {
                _logger.LogInformation("Solicitud recibida: listar todas las ventas.");

                var ventas = await _ventaService.ObtenerListaVentas();

                _logger.LogInformation("Se obtuvieron {Cantidad} ventas.", ventas.Count());

                return Ok(ventas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en el endpoint ListaVentas");
                return StatusCode(500, "Ocurrió un error interno en el servidor.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Venta>> VentaPorId(int id)
        {
            try
            {
                _logger.LogInformation("Solicitud recibida: obtener venta con id {Id}", id);

                var venta = await _ventaService.ObtenerVentaPorId(id);

                if (venta == null)
                {
                    _logger.LogWarning("No se encontró ninguna venta con el id {Id}", id);
                    return NotFound($"No se encontró la venta con el id {id}");
                }

                _logger.LogInformation("Venta con id {Id} obtenida correctamente.", id);
                return Ok(venta);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en el endpoint VentaPorId con id {Id}", id);
                return StatusCode(500, "Ocurrió un error interno en el servidor.");
            }
        }
    }
}
