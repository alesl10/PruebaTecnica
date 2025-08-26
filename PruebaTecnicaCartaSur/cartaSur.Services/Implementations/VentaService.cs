using AutoMapper;
using WebApplication1.Models.DTOs;
using WebApplication1.Models.Entities;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Services.Implementations
{
    public class VentaService : IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<VentaService> _logger;

        public VentaService(IVentaRepository ventaRepository, IMapper mapper, ILogger<VentaService> logger)
        {
            _ventaRepository = ventaRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<FechaMasVentasDTO> ObtenerFechaConMasVentas()
        {
            try
            {
                _logger.LogDebug("Iniciando ObtenerFechaConMasVentas en el servicio...");

                var fecha = await _ventaRepository.FechaConMasVentas();
                if (fecha == null)
                {
                    _logger.LogWarning("No hay ventas registradas en ObtenerFechaConMasVentas.");
                    return new FechaMasVentasDTO { Fecha = null, Mensaje = "No hay ventas registradas." };
                }

                var mensaje = $"Fecha con más ventas registradas: {fecha.Value:dd/MM/yyyy}";
                _logger.LogInformation("Resultado en ObtenerFechaConMasVentas: {Mensaje}", mensaje);

                return new FechaMasVentasDTO { Fecha = fecha, Mensaje = mensaje };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ObtenerFechaConMasVentas");
                throw;
            }
        }

        public async Task<IEnumerable<VentaDTO>> ObtenerListaVentas()
        {
            try
            {
                _logger.LogDebug("Iniciando ObtenerListaVentas...");

                var ventas = await _ventaRepository.ListaVentas();
                var ventasDto = _mapper.Map<IEnumerable<VentaDTO>>(ventas);

                _logger.LogInformation("Se obtuvieron {Cantidad} ventas en ObtenerListaVentas.", ventasDto.Count());

                return ventasDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ObtenerListaVentas");
                throw;
            }
        }

        public async Task<VentaDTO?> ObtenerVentaPorId(int id)
        {
            try
            {
                _logger.LogDebug("Iniciando ObtenerVentaPorId con Id {Id}", id);

                var venta = await _ventaRepository.VentaPorId(id);
                if (venta == null)
                {
                    _logger.LogWarning("No se encontró venta con Id {Id}", id);
                    return null;
                }

                var ventaDto = _mapper.Map<VentaDTO>(venta);
                _logger.LogInformation("Venta con Id {Id} obtenida correctamente.", id);

                return ventaDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en ObtenerVentaPorId con Id {Id}", id);
                throw;
            }
        }
    }
}
