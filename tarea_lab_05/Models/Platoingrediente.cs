using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Platoingrediente
{
    public int IdPlato { get; set; }

    public int IdIngrediente { get; set; }

    public decimal CantidadUsada { get; set; }

    public virtual Ingrediente IdIngredienteNavigation { get; set; } = null!;

    public virtual Plato IdPlatoNavigation { get; set; } = null!;
}
