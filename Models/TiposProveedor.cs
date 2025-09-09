using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class TiposProveedor
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool? Activo { get; set; }

    public virtual ICollection<Proveedore> Proveedores { get; set; } = new List<Proveedore>();
}
