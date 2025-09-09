using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

/// <summary>
/// Logros obtenidos al completar misiones
/// </summary>
public partial class Logro
{
    public int Id { get; set; }

    public int? MisionId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime? FechaLogro { get; set; }

    public bool? Activo { get; set; }

    public virtual Misione? Mision { get; set; }
}
