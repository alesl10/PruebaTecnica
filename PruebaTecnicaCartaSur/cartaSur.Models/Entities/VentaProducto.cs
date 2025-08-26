using System;
using System.Collections.Generic;

namespace WebApplication1.Models.Entities;

public partial class VentaProducto
{
    public int IdVenta { get; set; }

    public int IdProducto { get; set; }

    public int? Cantidad { get; set; }

    public decimal? PrecioProducto { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Venta IdVentaNavigation { get; set; } = null!;
}
