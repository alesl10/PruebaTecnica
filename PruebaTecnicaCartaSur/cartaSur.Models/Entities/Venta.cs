using System;
using System.Collections.Generic;

namespace WebApplication1.Models.Entities;

public partial class Venta
{
    public int IdVenta { get; set; }

    public DateTime? FechaVenta { get; set; }

    public int? ClienteId { get; set; }

    public int? EmpleadoId { get; set; }

    public int? SucursalId { get; set; }

    public decimal? ImporteTotal { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Empleado? Empleado { get; set; }

    public virtual Sucursal? Sucursal { get; set; }

    public virtual ICollection<VentaProducto> VentaProductos { get; set; } = new List<VentaProducto>();
}
