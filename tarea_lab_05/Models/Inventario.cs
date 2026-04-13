using System;
using System.Collections.Generic;

namespace tarea_lab_05.Models;

public partial class Inventario
{
    public int IdInventario { get; set; }

    public decimal? StockActual { get; set; }

    public decimal? StockMinimo { get; set; }

    public int? IdIngrediente { get; set; }

    public int? IdSucursal { get; set; }

    public virtual Ingrediente? IdIngredienteNavigation { get; set; }

    public virtual Sucursal? IdSucursalNavigation { get; set; }
}
