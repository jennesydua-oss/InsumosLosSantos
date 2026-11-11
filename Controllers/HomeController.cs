
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.ViewModels;

namespace TiendaMVC.Controllers;

// El Centro de control solo lo ven usuarios con sesión iniciada.
// Las páginas de error (404 y 500) quedan públicas con [AllowAnonymous].
[Authorize(Roles = "Administrador,Ventas,Operaciones")]
public class HomeController : Controller
{
    private readonly TiendaContext _context;
    private readonly ILogger<HomeController> _logger;
    private readonly UserManager<Usuario> _userManager;

    public HomeController(
        TiendaContext context,
        ILogger<HomeController> logger,
        UserManager<Usuario> userManager)
    {
        _context = context;
        _logger = logger;
        _userManager = userManager;
    }

    // Centro de control: solo consulta datos (no modifica nada).
    public async Task<IActionResult> Index()
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);
        var hace30Dias = hoy.AddDays(-30);

        var usuario = await _userManager.GetUserAsync(User);

        var productosActivos = _context.Productos
            .AsNoTracking()
            .Where(p => p.Estado_Id == 1);

        var pedidosHoy = _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Fecha >= hoy && p.Fecha < manana);

        var model = new HomeDashboardViewModel
        {
            NombreUsuario = usuario?.Nombre ?? User.Identity?.Name ?? "",
            RolVisible =
                User.IsInRole("Administrador") ? "Administración" :
                User.IsInRole("Ventas") ? "Ventas" : "Operaciones",
            Ahora = DateTime.Now,

            VentasHoy = await pedidosHoy.SumAsync(p => (decimal?)p.Total) ?? 0,
            PedidosHoy = await pedidosHoy.CountAsync(),

            ProductosActivos = await productosActivos.CountAsync(),
            BajoMinimo = await productosActivos.CountAsync(p => p.Stock > 0 && p.Stock <= p.Stock_Minimo),
            Agotados = await productosActivos.CountAsync(p => p.Stock == 0),
            ClientesActivos = await _context.Clientes.CountAsync(c => c.Estado_Id == 1),
            PedidosRegistrados = await _context.Pedidos.CountAsync(),

            EsAdministrador = User.IsInRole("Administrador"),
            PuedeVender = User.IsInRole("Administrador") || User.IsInRole("Ventas"),
            PuedeGestionarInventario = User.IsInRole("Administrador") || User.IsInRole("Operaciones")
        };

        // Necesita tu atención: primero los agotados, luego los más lejos del mínimo.
        model.Atencion = await productosActivos
            .Where(p => p.Stock <= p.Stock_Minimo)
            .OrderBy(p => p.Stock == 0 ? 0 : 1)
            .ThenBy(p => p.Stock_Minimo == 0 ? 1.0 : (double)p.Stock / p.Stock_Minimo)
            .Take(4)
            .Select(p => new AtencionItem
            {
                Producto_Id = p.Producto_Id,
                Nombre = p.Nombre,
                Ubicacion = p.Ubicacion,
                Stock = p.Stock,
                Stock_Minimo = p.Stock_Minimo
            })
            .ToListAsync();

        // Actividad reciente: pedidos y movimientos manuales de inventario.
        // (Las salidas por venta no se repiten: ya aparecen como pedido.)
        var ultimosPedidos = await _context.Pedidos
            .AsNoTracking()
            .OrderByDescending(p => p.Fecha)
            .Take(6)
            .Select(p => new
            {
                p.Pedido_Id,
                p.Fecha,
                p.Total,
                Usuario = p.Usuario!.Nombre,
                Cliente = p.Cliente!.Nombre
            })
            .ToListAsync();

        var ultimosMovimientos = await _context.MovimientosInventario
            .AsNoTracking()
            .Where(m => m.Tipo != TiposMovimiento.Venta)
            .OrderByDescending(m => m.Fecha)
            .Take(6)
            .Select(m => new
            {
                m.Fecha,
                m.Tipo,
                m.Cantidad,
                Producto = m.Producto!.Nombre,
                Usuario = m.Usuario!.Nombre
            })
            .ToListAsync();

        model.Actividad = ultimosPedidos
            .Select(p => new ActividadItem
            {
                Fecha = p.Fecha,
                Tipo = "pedido",
                Pedido_Id = p.Pedido_Id,
                Texto = $"{p.Usuario} registró el pedido #{p.Pedido_Id} a {p.Cliente} por {Colones(p.Total)}"
            })
            .Concat(ultimosMovimientos.Select(m => new ActividadItem
            {
                Fecha = m.Fecha,
                Tipo = m.Tipo == TiposMovimiento.Entrada ? "entrada" : "salida",
                Texto = m.Tipo == TiposMovimiento.Entrada
                    ? $"{m.Usuario} recibió {m.Cantidad} de {m.Producto}"
                    : $"{m.Usuario} sacó {m.Cantidad} de {m.Producto}"
            }))
            .OrderByDescending(a => a.Fecha)
            .Take(6)
            .ToList();

        // Pedidos de los últimos 30 días agrupados por la zona del cliente.
        model.PedidosPorZona = await _context.Pedidos
            .AsNoTracking()
            .Where(p => p.Fecha >= hace30Dias)
            .GroupBy(p => p.Cliente!.Zona)
            .Select(g => new ZonaItem { Zona = g.Key, Pedidos = g.Count() })
            .OrderByDescending(z => z.Pedidos)
            .ToListAsync();

        return View(model);
    }

    // Formato de colones como en el diseño: ₡53 540.
    private static string Colones(decimal monto) =>
        "₡" + Math.Round(monto).ToString("N0").Replace(",", " ");

    // 404 directo (por ejemplo, desde un NotFound() de un controlador).
    [AllowAnonymous]
    public IActionResult NoEncontrado()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View();
    }

    // Llega aquí por UseStatusCodePagesWithReExecute("/Home/Estado/{0}")
    // cuando una página responde 404, 400, 405, etc. sin contenido.
    [AllowAnonymous]
    [Route("Home/Estado/{codigo:int}")]
    public IActionResult Estado(int codigo)
    {
        var original = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

        if (codigo == StatusCodes.Status404NotFound)
        {
            _logger.LogInformation(
                "404: no se encontró {Ruta}.",
                original?.OriginalPath ?? "(desconocida)");

            return View(nameof(NoEncontrado));
        }

        _logger.LogWarning(
            "Código {Codigo} en {Ruta}.",
            codigo,
            original?.OriginalPath ?? "(desconocida)");

        return View("Error", new ErrorViewModel
        {
            Codigo = codigo,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    // Llega aquí por UseExceptionHandler("/Home/Error") cuando ocurre un
    // error no controlado (500). Registra el error completo en el log y
    // muestra al usuario solo un mensaje amable con un código de referencia.
    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var error = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (error != null)
        {
            _logger.LogError(
                error.Error,
                "Error no controlado en {Ruta}. Referencia: {RequestId}",
                error.Path,
                requestId);

            // Si el error ocurrió en la API, se responde JSON en vez de una página.
            if (error.Path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            {
                return Problem(
                    title: "Ocurrió un error inesperado.",
                    statusCode: StatusCodes.Status500InternalServerError,
                    instance: requestId);
            }
        }

        Response.StatusCode = StatusCodes.Status500InternalServerError;

        return View(new ErrorViewModel
        {
            Codigo = StatusCodes.Status500InternalServerError,
            RequestId = requestId
        });
    }

    // Solo para la demo: provoca un error a propósito para mostrar la
    // vista 500 y el registro en el log. Únicamente el Administrador.
    [Authorize(Roles = "Administrador")]
    public IActionResult ProbarError()
    {
        throw new InvalidOperationException(
            "Error de prueba lanzado desde /Home/ProbarError para la demo.");
    }
}
