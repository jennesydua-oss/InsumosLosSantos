using Microsoft.AspNetCore.Identity;

namespace TiendaMVC.Models;

public class Usuario : IdentityUser<int>
{
    public string Nombre { get; set; } = null!;

    public int Estado_Id { get; set; }

    public virtual Estado? Estado { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}