using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Ingrediente
{
    public int IdIngrediente { get; set; }

    public string Nombre { get; set; } = null!;

    public string? UnidadMedida { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<Platoingrediente> Platoingredientes { get; set; } = new List<Platoingrediente>();
}
