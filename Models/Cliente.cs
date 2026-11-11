namespace TiendaMVC.Models;

public partial class Cliente
{
    public int Cliente_Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Cedula { get; set; } = null!;

    // Zona de Los Santos: Tarrazú, Dota o León Cortés.
    public string Zona { get; set; } = null!;

    public string? Direccion { get; set; }

    public string Telefono { get; set; } = null!;

    // Persona de contacto (ejemplo: don Álvaro Mora).
    public string? Contacto { get; set; }

    public string? Correo { get; set; }

    public decimal Limite_Credito { get; set; }

    public int Dias_Credito { get; set; }

    public int? Descuento_Id { get; set; }

    public int Estado_Id { get; set; }

    public virtual Descuento? Descuento { get; set; }

    public virtual Estado? Estado { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
