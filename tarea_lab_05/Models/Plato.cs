using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Plato
{
    public int IdPlato { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public virtual ICollection<Detallepedido> Detallepedidos { get; set; } = new List<Detallepedido>();

    public virtual ICollection<Platoingrediente> Platoingredientes { get; set; } = new List<Platoingrediente>();
}
