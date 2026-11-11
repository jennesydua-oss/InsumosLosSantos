namespace TiendaMVC.Models;

public partial class Categoria
{
    public int Categoria_Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int Estado_Id { get; set; }

    public virtual Estado? Estado { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
