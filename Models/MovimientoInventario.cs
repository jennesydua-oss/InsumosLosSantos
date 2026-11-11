namespace TiendaMVC.Models;

/// <summary>
/// Bitácora de inventario: cada cambio de stock queda registrado con
/// quién lo hizo, cuándo, por qué y cómo estaba el stock antes y después.
/// </summary>
public class MovimientoInventario
{
    public int Movimiento_Id { get; set; }

    public int Producto_Id { get; set; }

    // Uno de los valores de TiposMovimiento (Entrada, Salida o Venta).
    public string Tipo { get; set; } = null!;

    // Unidades que entraron o salieron (siempre positivo).
    public int Cantidad { get; set; }

    public int Stock_Anterior { get; set; }

    public int Stock_Nuevo { get; set; }

    public string? Nota { get; set; }

    // Solo para salidas por venta: el pedido que las generó.
    public int? Pedido_Id { get; set; }

    public int Usuario_Id { get; set; }

    public DateTime Fecha { get; set; }

    public virtual Producto? Producto { get; set; }

    public virtual Pedido? Pedido { get; set; }

    public virtual Usuario? Usuario { get; set; }
}

/// <summary>Tipos de movimiento permitidos.</summary>
public static class TiposMovimiento
{
    // Entra mercadería (compra a proveedor, devolución...): suma stock.
    public const string Entrada = "Entrada";

    // Sale mercadería que no es venta (daño, vencimiento, pérdida...): resta stock.
    public const string Salida = "Salida";

    // Salida automática al confirmar un pedido.
    public const string Venta = "Venta";
}
