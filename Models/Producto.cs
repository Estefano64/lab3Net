using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class Producto
{
    public int Id { get; set; }

    public int? ProveedorId { get; set; }

    public int? TipoProductoId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public int? Stock { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual Proveedore? Proveedor { get; set; }

    public virtual TiposProducto? TipoProducto { get; set; }
}
