namespace TiendaMVC.Models;

// Se mapea a la tabla Detalle_Pedido (ver TiendaContext).
public partial class DetallePedido
{
    public int Detalle_Pedido_Id { get; set; }

    public int Pedido_Id { get; set; }

    public int Producto_Id { get; set; }

    public int Cantidad { get; set; }

    // Precio y porcentaje de impuesto "congelados" al momento de la venta (historico).
    public decimal Precio_Unidad { get; set; }

    // El descuento es opcional: una linea puede no llevar descuento.
    public int? Descuento_Id { get; set; }

    public decimal Porcentaje_Impuesto { get; set; }

    public decimal Total { get; set; }

    public int Estado_Id { get; set; }

    public virtual Pedido? Pedido { get; set; }

    public virtual Producto? Producto { get; set; }

    public virtual Descuento? Descuento { get; set; }

    public virtual Estado? Estado { get; set; }
}
