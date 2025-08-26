using System;
using System.Collections.Generic;

namespace WebApplication1.Models.Entities;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public bool? Estado { get; set; }

    public string? Dni { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
