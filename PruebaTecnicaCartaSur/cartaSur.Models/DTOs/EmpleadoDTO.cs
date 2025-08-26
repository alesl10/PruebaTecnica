namespace WebApplication1.Models.DTOs
{
    public class EmpleadoDTO
    {
        public int IdEmpleado { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public bool? Estado { get; set; }
        public string? Dni { get; set; }
    }
}
