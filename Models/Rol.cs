using Microsoft.AspNetCore.Identity;

namespace TiendaMVC.Models;

public class Rol : IdentityRole<int>
{
    public int Estado_Id { get; set; }

    public virtual Estado? Estado { get; set; }
}