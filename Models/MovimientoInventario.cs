namespace TiendaMVC.Models;

public class MovimientoInventario
{
    public int Movimiento_Id { get; set; }

    public int Producto_Id { get; set; }

    // Entrada, Salida o Venta.
    public string Tipo { get; set; } = null!;

    // Siempre positivo.
    public int Cantidad { get; set; }

    public int Stock_Anterior { get; set; }

    public int Stock_Nuevo { get; set; }

    public string? Nota { get; set; }

    // Solo cuando es una venta.
    public int? Pedido_Id { get; set; }

    public int Usuario_Id { get; set; }

    public DateTime Fecha { get; set; }

    public virtual Producto? Producto { get; set; }

    public virtual Pedido? Pedido { get; set; }

    public virtual Usuario? Usuario { get; set; }
}

public static class TiposMovimiento
{
    // Suma stock.
    public const string Entrada = "Entrada";

    // Resta stock (daño, vencimiento, pérdida).
    public const string Salida = "Salida";

    // Salida automática al registrar un pedido.
    public const string Venta = "Venta";
}
