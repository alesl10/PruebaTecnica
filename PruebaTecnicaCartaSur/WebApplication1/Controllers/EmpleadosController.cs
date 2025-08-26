using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.DTOs;
using WebApplication1.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadoService _empleadoService;
        private readonly ILogger<EmpleadosController> _logger;

        public EmpleadosController(IEmpleadoService empleadoService, ILogger<EmpleadosController> logger)
        {
            _empleadoService = empleadoService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmpleadoDTO>>> ListaEmpleados()
        {
            try
            {
                _logger.LogInformation("Se recibió solicitud para obtener la lista de empleados.");

                var empleados = await _empleadoService.ObtenerListaEmpleados();

                if (!empleados.Any())
                {
                    _logger.LogWarning("La lista de empleados está vacía.");
                    return NotFound("No hay empleados registrados.");
                }

                _logger.LogInformation("Se devolvió la lista de empleados con {Cantidad} registros.", empleados.Count());

                return Ok(empleados);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de empleados en el controlador.");
                return StatusCode(500, "Ocurrió un error interno al obtener los empleados.");
            }
        }
    }
}
