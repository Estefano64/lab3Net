using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class Venta
{
    public int Id { get; set; }

    public int? CuentaId { get; set; }

    public DateTime? FechaVenta { get; set; }

    public decimal Total { get; set; }

    public string? Estado { get; set; }

    public virtual Cuenta? Cuenta { get; set; }

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual ICollection<Misione> Misiones { get; set; } = new List<Misione>();
}
