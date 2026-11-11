using System.ComponentModel.DataAnnotations;

namespace TiendaMVC.ViewModels;

public class PrecioViewModel
{
    public int Producto_Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public decimal PrecioActual { get; set; }

    [Range(0.01, 99999999, ErrorMessage = "El precio debe ser mayor a 0.")]
    [Display(Name = "Precio nuevo")]
    public decimal PrecioNuevo { get; set; }
}
