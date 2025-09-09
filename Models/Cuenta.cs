using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class Cuenta
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string NumeroCuenta { get; set; } = null!;

    public decimal? Saldo { get; set; }

    public string? Estado { get; set; }

    public int? CampanasId { get; set; }

    public virtual Campana? Campanas { get; set; }

    public virtual ICollection<Transferencia> TransferenciaCuentaDestinos { get; set; } = new List<Transferencia>();

    public virtual ICollection<Transferencia> TransferenciaCuentaOrigens { get; set; } = new List<Transferencia>();

    public virtual User? User { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
