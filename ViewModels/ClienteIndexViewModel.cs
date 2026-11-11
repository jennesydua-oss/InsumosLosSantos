using Microsoft.AspNetCore.Mvc.Rendering;
using TiendaMVC.Models;

namespace TiendaMVC.ViewModels;

public class ClienteIndexViewModel
{
    public List<Cliente> Clientes { get; set; } = [];

    public string? Buscar { get; set; }

    public string? Zona { get; set; }

    public int EstadoId { get; set; } = 1;

    public List<SelectListItem> Zonas { get; set; } = [];

    public List<SelectListItem> Estados { get; set; } = [];

    public PaginacionViewModel Paginacion { get; set; } = new();
}
