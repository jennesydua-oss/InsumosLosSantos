namespace TiendaMVC.ViewModels.Api;

// Datos que recibe y devuelve la API POST /api/pedidos/calcular.

/// <summary>Una línea del pedido tal como la envía el navegador.</summary>
public class LineaCalculoRequest
{
    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    // Descuento elegido del catálogo (null = sin descuento).
    // Se envía el Id y no el porcentaje para que el servidor use el valor real de la base.
    public int? DescuentoId { get; set; }
}

/// <summary>Resultado de una línea, calculado con los precios de la base de datos.</summary>
public class LineaCalculoResponse
{
    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public decimal PorcentajeDescuento { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }

    public int Stock { get; set; }

    public bool StockSuficiente { get; set; }
}

/// <summary>Totales del pedido que muestra la pantalla en vivo.</summary>
public class CalculoPedidoResponse
{
    public decimal Subtotal { get; set; }

    public decimal Impuestos { get; set; }

    public decimal Total { get; set; }

    public List<LineaCalculoResponse> Lineas { get; set; } = new();
}
