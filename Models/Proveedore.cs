using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class Proveedore
{
    public int Id { get; set; }

    public int? TipoProveedorId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Cupone> Cupones { get; set; } = new List<Cupone>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();

    public virtual TiposProveedor? TipoProveedor { get; set; }
}
