using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

/// <summary>
/// Misiones asignadas a los usuarios
/// </summary>
public partial class Misione
{
    public int Id { get; set; }

    public int? VentaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool? Completada { get; set; }

    public DateOnly? FechaAsignacion { get; set; }

    public virtual ICollection<Logro> Logros { get; set; } = new List<Logro>();

    public virtual Venta? Venta { get; set; }
}
