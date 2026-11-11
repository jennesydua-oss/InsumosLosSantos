
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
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

    public HomeController(TiendaContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeDashboardViewModel
        {
            ProductosActivos = await _context.Productos.CountAsync(p => p.Estado_Id == 1),

            BajoMinimo = await _context.Productos.CountAsync(p =>
                p.Estado_Id == 1 &&
                p.Stock > 0 &&
                p.Stock <= p.Stock_Minimo),

            Agotados = await _context.Productos.CountAsync(p =>
                p.Estado_Id == 1 &&
                p.Stock == 0),

            ClientesActivos = await _context.Clientes.CountAsync(c =>
                c.Estado_Id == 1),

            PedidosRegistrados = await _context.Pedidos.CountAsync()
        };

        return View(model);
    }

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
