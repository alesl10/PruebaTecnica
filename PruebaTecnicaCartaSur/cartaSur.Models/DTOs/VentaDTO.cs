namespace WebApplication1.Models.DTOs
{
    public class VentaDTO
    {
        public int IdVenta { get; set; }
        public DateTime? FechaVenta { get; set; }
        public decimal? ImporteTotal { get; set; }
        public string? NombreCliente { get; set; }
        public string? NombreEmpleado { get; set; }
        public string? NombreSucursal { get; set; }
    }
}
