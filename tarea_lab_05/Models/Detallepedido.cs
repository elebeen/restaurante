using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Detallepedido
{
    public int IdDetalle { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public int? IdPedido { get; set; }

    public int? IdPlato { get; set; }

    public virtual Pedido? IdPedidoNavigation { get; set; }

    public virtual Plato? IdPlatoNavigation { get; set; }
}
