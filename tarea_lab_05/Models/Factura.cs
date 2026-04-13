using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public DateTime? FechaEmision { get; set; }

    public decimal Total { get; set; }

    public string? MetodoPago { get; set; }

    public int? IdPedido { get; set; }

    public virtual Pedido? IdPedidoNavigation { get; set; }
}
