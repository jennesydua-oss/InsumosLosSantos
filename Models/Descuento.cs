namespace TiendaMVC.Models;

public partial class Descuento
{
    public int Descuento_Id { get; set; }

    public string Nombre { get; set; } = null!;

    // Porcentaje que se descuenta antes del IVA (ejemplo: 5 = 5%).
    public decimal Porcentaje { get; set; }

    public int Estado_Id { get; set; }

    public virtual Estado? Estado { get; set; }
}
