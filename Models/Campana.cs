using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

/// <summary>
/// Campañas promovidas por coordinadores
/// </summary>
public partial class Campana
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public string? Horario { get; set; }

    public string? Lugar { get; set; }

    public string? NroContacto { get; set; }

    public decimal? Presupuesto { get; set; }

    public bool? Estado { get; set; }

    public virtual ICollection<Cuenta> Cuenta { get; set; } = new List<Cuenta>();

    public virtual ICollection<Cupone> Cupones { get; set; } = new List<Cupone>();

    public virtual User? User { get; set; }
}
