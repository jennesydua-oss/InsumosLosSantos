namespace TiendaMVC.ViewModels;

/// <summary>Datos del Centro de control (pantalla A04 del Figma).</summary>
public class HomeDashboardViewModel
{
    // ---------- Saludo ----------
    public string NombreUsuario { get; set; } = "";

    // "Administración", "Ventas" u "Operaciones".
    public string RolVisible { get; set; } = "";

    public DateTime Ahora { get; set; } = DateTime.Now;

    public string Saludo =>
        Ahora.Hour < 12 ? "Buenos días" :
        Ahora.Hour < 19 ? "Buenas tardes" :
        "Buenas noches";

    // ---------- Resumen de hoy ----------
    public decimal VentasHoy { get; set; }

    public int PedidosHoy { get; set; }

    // ---------- Totales ----------
    public int ProductosActivos { get; set; }

    public int BajoMinimo { get; set; }

    public int Agotados { get; set; }

    public int ClientesActivos { get; set; }

    public int PedidosRegistrados { get; set; }

    public int TotalAtencion => BajoMinimo + Agotados;

    // ---------- Secciones ----------
    public List<AtencionItem> Atencion { get; set; } = new();

    public List<ActividadItem> Actividad { get; set; } = new();

    public List<ZonaItem> PedidosPorZona { get; set; } = new();

    // Para mostrar u ocultar acciones según el rol.
    public bool PuedeVender { get; set; }

    public bool PuedeGestionarInventario { get; set; }

    public bool EsAdministrador { get; set; }
}

/// <summary>Producto agotado o por debajo del mínimo.</summary>
public class AtencionItem
{
    public int Producto_Id { get; set; }

    public string Nombre { get; set; } = "";

    public string? Ubicacion { get; set; }

    public int Stock { get; set; }

    public int Stock_Minimo { get; set; }

    public bool Agotado => Stock == 0;
}

/// <summary>Una línea de "Actividad reciente" (pedido o movimiento de inventario).</summary>
public class ActividadItem
{
    public DateTime Fecha { get; set; }

    public string Texto { get; set; } = "";

    // "pedido", "entrada" o "salida" (para el color del punto).
    public string Tipo { get; set; } = "";

    public int? Pedido_Id { get; set; }
}

/// <summary>Cantidad de pedidos por zona del cliente.</summary>
public class ZonaItem
{
    public string Zona { get; set; } = "";

    public int Pedidos { get; set; }
}
