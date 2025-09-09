using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

/// <summary>
/// Usuarios del sistema educativo
/// </summary>
public partial class User
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    /// <summary>
    /// para estudiantes
    /// </summary>
    public string? CodigoEstudiante { get; set; }

    public int? RoleId { get; set; }

    public bool? Activo { get; set; }

    public string Empresa { get; set; } = null!;

    public string Universidad { get; set; } = null!;

    public virtual ICollection<Campana> Campanas { get; set; } = new List<Campana>();

    public virtual ICollection<Cuenta> Cuenta { get; set; } = new List<Cuenta>();

    public virtual Role? Role { get; set; }
}
