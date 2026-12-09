namespace TiendaMVC.ViewModels.Api;

// Datos de la API api/pedidos/calcular.

public class LineaCalculoRequest
{
    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    // Id del descuento (null si no tiene).
    public int? DescuentoId { get; set; }

    // Descuento de monto fijo en colones (null si no tiene).
    public decimal? DescuentoFijo { get; set; }
}

public class LineaCalculoResponse
{
    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public decimal PorcentajeDescuento { get; set; }

    public decimal DescuentoFijo { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }

    public int Stock { get; set; }

    public bool StockSuficiente { get; set; }
}

public class CalculoPedidoResponse
{
    public decimal Subtotal { get; set; }

    public decimal Impuestos { get; set; }

    public decimal Total { get; set; }

    public List<LineaCalculoResponse> Lineas { get; set; } = new();
}
