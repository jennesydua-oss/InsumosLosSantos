using Microsoft.AspNetCore.Mvc.Rendering;
using TiendaMVC.Models;

namespace TiendaMVC.ViewModels;

public class ProductoFormViewModel
{
    public Producto Producto { get; set; } = new();

    // Foto nueva seleccionada en el formulario (JPG o PNG).
    public IFormFile? ImagenArchivo { get; set; }

    // Marcado cuando el usuario quiere quitar la foto actual (solo al editar).
    public bool QuitarImagen { get; set; }

    public List<SelectListItem> Categorias { get; set; } = [];

    public List<SelectListItem> Estados { get; set; } = [];

    public List<SelectListItem> Impuestos { get; set; } = [];
}
