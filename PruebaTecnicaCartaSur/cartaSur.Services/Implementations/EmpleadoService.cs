using AutoMapper;
using WebApplication1.Models.DTOs;
using WebApplication1.Models.Entities;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Services.Implementations
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository _empleadoRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<EmpleadoService> _logger;

        public EmpleadoService(IEmpleadoRepository empleadoRepository, IMapper mapper, ILogger<EmpleadoService> logger)
        {
            _empleadoRepository = empleadoRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<EmpleadoDTO>> ObtenerListaEmpleados()
        {
            try
            {
                _logger.LogInformation("Iniciando proceso para obtener la lista de empleados.");

                var empleados = await _empleadoRepository.ObtenerListaEmpleados();

                if (!empleados.Any())
                {
                    _logger.LogWarning("No se encontraron empleados en la base de datos.");
                }
                else
                {
                    _logger.LogInformation("Se obtuvieron {Cantidad} empleados de la base de datos.", empleados.Count());
                }

                return _mapper.Map<IEnumerable<EmpleadoDTO>>(empleados);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en EmpleadoService al obtener la lista de empleados.");
                throw;
            }
        }
    }
}
