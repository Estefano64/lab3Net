using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class Cupone
{
    public int Id { get; set; }

    public int? CampanaId { get; set; }

    public int? ProveedorId { get; set; }

    public string Codigo { get; set; } = null!;

    public string? TipoDescuento { get; set; }

    public decimal ValorDescuento { get; set; }

    public DateOnly FechaExpiracion { get; set; }

    public bool? Activo { get; set; }

    public virtual Campana? Campana { get; set; }

    public virtual Proveedore? Proveedor { get; set; }
}
