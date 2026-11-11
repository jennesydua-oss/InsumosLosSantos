using Microsoft.AspNetCore.Mvc.Rendering;
using TiendaMVC.Models;

namespace TiendaMVC.ViewModels;

public class ClienteFormViewModel
{
    public Cliente Cliente { get; set; } = new();

    public List<SelectListItem> Zonas { get; set; } = [];

    public List<SelectListItem> Descuentos { get; set; } = [];

    public List<SelectListItem> Estados { get; set; } = [];
}
