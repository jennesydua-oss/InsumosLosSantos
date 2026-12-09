using System.ComponentModel.DataAnnotations;

namespace TiendaMVC.Models;

public class PedidoCreateViewModel
{
    [Required(ErrorMessage = "Debe seleccionar un cliente.")]
    public int Cliente_Id { get; set; }

    public List<PedidoLineaCreateViewModel> Lineas { get; set; } = new()
    {
        new PedidoLineaCreateViewModel()
    };
}

public class PedidoLineaCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto.")]
    public int Producto_Id { get; set; }

    [Range(1, 100000, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; } = 1;

    public int? Descuento_Id { get; set; }

    // Descuento de monto fijo en colones (opcional).
    [Range(0, 100000000, ErrorMessage = "El descuento fijo no puede ser negativo.")]
    public decimal? Descuento_Fijo { get; set; }
}