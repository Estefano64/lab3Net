using System;
using System.Collections.Generic;

namespace Lab3UlisesSoto.Models;

public partial class Transferencia
{
    public int Id { get; set; }

    public int? CuentaOrigenId { get; set; }

    public int? CuentaDestinoId { get; set; }

    public DateOnly FechaTransferencia { get; set; }

    public decimal Monto { get; set; }

    public string? Estado { get; set; }

    public virtual Cuenta? CuentaDestino { get; set; }

    public virtual Cuenta? CuentaOrigen { get; set; }
}
