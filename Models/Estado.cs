namespace TiendaMVC.Models;

// Catálogo de estados (Activo / Archivado). Todas las demás tablas lo referencian con Estado_Id.
public partial class Estado
{
    public int Estado_Id { get; set; }

    public string Nombre { get; set; } = null!;
}
