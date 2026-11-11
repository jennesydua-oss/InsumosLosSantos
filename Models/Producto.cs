namespace TiendaMVC.Models;

public partial class Producto
{
    public int Producto_Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Codigo { get; set; } = null!;

    public int Categoria_Id { get; set; }

    // Presentación de venta: "saco de 46 kg", "botella de 1 L", "por unidad".
    public string Unidad { get; set; } = null!;

    public decimal Precio { get; set; }

    // Porcentaje de IVA (1 = insumo agropecuario, 13 = herramientas y otros).
    public decimal Impuesto { get; set; }

    public int Stock { get; set; }

    public int Stock_Minimo { get; set; }

    // Estante de la bodega (ejemplo: B-2).
    public string? Ubicacion { get; set; }

    public string? Imagen { get; set; }

    public int Estado_Id { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual Estado? Estado { get; set; }

    public virtual ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}
