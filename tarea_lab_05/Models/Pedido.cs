using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Pedido
{
    public int IdPedido { get; set; }

    public DateTime? FechaHora { get; set; }

    public string? Estado { get; set; }

    public int? IdCliente { get; set; }

    public int? IdMesa { get; set; }

    public virtual ICollection<Detallepedido> Detallepedidos { get; set; } = new List<Detallepedido>();

    public virtual Factura? Factura { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual Mesa? IdMesaNavigation { get; set; }
}
