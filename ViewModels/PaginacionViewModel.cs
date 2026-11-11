namespace TiendaMVC.ViewModels;

// Datos que necesita el partial _Paginacion para dibujar los botones de pagina.
public class PaginacionViewModel
{
    public int PaginaActual { get; set; } = 1;

    public int TamanoPagina { get; set; } = 5;

    public int TotalRegistros { get; set; }

    public int TotalPaginas => (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);

    // Filtros activos (buscar, categoria, estado...) para no perderlos al cambiar de pagina.
    public Dictionary<string, string> Filtros { get; set; } = new();
}
