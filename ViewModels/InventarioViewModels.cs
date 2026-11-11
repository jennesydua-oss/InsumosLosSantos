using System.ComponentModel.DataAnnotations;
using TiendaMVC.Models;

namespace TiendaMVC.ViewModels;

/// <summary>Datos del formulario "Registrar movimiento".</summary>
public class MovimientoFormViewModel
{
    [Required(ErrorMessage = "Seleccione un producto.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int Producto_Id { get; set; }

    [Required(ErrorMessage = "Indique qué pasó.")]
    [RegularExpression("^(Entrada|Salida)$", ErrorMessage = "Tipo de movimiento no válido.")]
    [Display(Name = "Qué pasó")]
    public string Tipo { get; set; } = TiposMovimiento.Entrada;

    [Required(ErrorMessage = "Indique la cantidad.")]
    [Range(1, 100000, ErrorMessage = "La cantidad debe estar entre 1 y 100 000.")]
    [Display(Name = "Cantidad")]
    public int? Cantidad { get; set; }

    [Required(ErrorMessage = "Escriba una nota (factura, motivo, etc.).")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "La nota debe tener entre 3 y 200 caracteres.")]
    [Display(Name = "Nota")]
    public string? Nota { get; set; }
}

/// <summary>Producto en el listado de inventario.</summary>
public class InventarioProductoViewModel
{
    public int Producto_Id { get; set; }

    public string Codigo { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string Unidad { get; set; } = "";

    public string? Ubicacion { get; set; }

    public int Stock { get; set; }

    public int Stock_Minimo { get; set; }

    public bool Agotado => Stock == 0;

    public bool BajoMinimo => Stock > 0 && Stock <= Stock_Minimo;

    // Porcentaje de la barra: el máximo de referencia es el doble del mínimo.
    public int PorcentajeBarra =>
        Stock_Minimo <= 0
            ? (Stock > 0 ? 100 : 0)
            : Math.Min(100, (int)Math.Round(Stock * 100.0 / (Stock_Minimo * 2)));
}

/// <summary>Una línea de "Últimos movimientos".</summary>
public class MovimientoResumenViewModel
{
    public DateTime Fecha { get; set; }

    public string Tipo { get; set; } = "";

    public int Cantidad { get; set; }

    public int Stock_Anterior { get; set; }

    public int Stock_Nuevo { get; set; }

    public string Producto { get; set; } = "";

    public string Usuario { get; set; } = "";

    public string? Nota { get; set; }

    public int? Pedido_Id { get; set; }
}

/// <summary>Toda la información de la pantalla de Inventario.</summary>
public class InventarioIndexViewModel
{
    public List<InventarioProductoViewModel> Productos { get; set; } = new();

    public string? Buscar { get; set; }

    // "todos", "bajo" (bajo el mínimo) o "agotado".
    public string Filtro { get; set; } = "todos";

    public int TotalBajoMinimo { get; set; }

    public int TotalAgotados { get; set; }

    public PaginacionViewModel Paginacion { get; set; } = new();

    // Lista completa de productos activos para el <select> del formulario.
    public List<InventarioProductoViewModel> ProductosFormulario { get; set; } = new();

    public MovimientoFormViewModel Formulario { get; set; } = new();

    public List<MovimientoResumenViewModel> UltimosMovimientos { get; set; } = new();
}
