using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Sucursal
{
    public int IdSucursal { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Direccion { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<Mesa> Mesas { get; set; } = new List<Mesa>();
}
