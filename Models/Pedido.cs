namespace TiendaMVC.Models;

public partial class Pedido
{
    public int Pedido_Id { get; set; }

    public int Cliente_Id { get; set; }

    public int Usuario_Id { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Impuestos { get; set; }

    public decimal Total { get; set; }

    public int Estado_Id { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Usuario? Usuario { get; set; }

    public virtual Estado? Estado { get; set; }

    public virtual ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}
