using Microsoft.AspNetCore.Mvc.Rendering;
using TiendaMVC.Models;

namespace TiendaMVC.ViewModels;

public class ProductoIndexViewModel
{
    public List<Producto> Productos { get; set; } = [];

    // Valores de los filtros (se vuelven a mostrar en el formulario de búsqueda).
    public string? Buscar { get; set; }

    public int? CategoriaId { get; set; }

    public int EstadoId { get; set; } = 1;

    public List<SelectListItem> Categorias { get; set; } = [];

    public List<SelectListItem> Estados { get; set; } = [];

    public PaginacionViewModel Paginacion { get; set; } = new();

    // Producto que se muestra en la ficha de la derecha (pantalla A06 del Figma).
    public Producto? Seleccionado { get; set; }

    public int TotalCategorias { get; set; }
}
