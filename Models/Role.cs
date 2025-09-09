using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

/// <summary>
/// Roles del sistema: estudiante y coordinador
/// </summary>
public partial class Role
{
    public int Id { get; set; }

    /// <summary>
    /// estudiante, coordinador
    /// </summary>
    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    /// <summary>
    /// permisos específicos por rol
    /// </summary>
    public string? Permisos { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
