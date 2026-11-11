using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.ViewModels;

namespace TiendaMVC.Controllers;

/// <summary>
/// Inventario: consulta de existencias y ajustes de stock (entradas y salidas).
/// Solo Administrador y Operaciones. Ventas recibe "Acceso denegado".
/// Cada ajuste queda en la bitácora Movimiento_Inventario.
/// </summary>
[Authorize(Roles = "Administrador,Operaciones")]
public class InventarioController : Controller
{
    private const int TamanoPagina = 8;
    private const int CantidadUltimosMovimientos = 8;

    private readonly TiendaContext _context;
    private readonly UserManager<Usuario> _userManager;
    private readonly ILogger<InventarioController> _logger;

    public InventarioController(
        TiendaContext context,
        UserManager<Usuario> userManager,
        ILogger<InventarioController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    // GET: /Inventario
    // productoId: producto preseleccionado en el formulario (al hacer clic en la lista).
    public async Task<IActionResult> Index(
        string? buscar,
        string filtro = "todos",
        int pagina = 1,
        int? productoId = null)
    {
        var formulario = new MovimientoFormViewModel
        {
            Producto_Id = productoId ?? 0
        };

        var viewModel = await ConstruirIndexAsync(buscar, filtro, pagina, formulario);

        return View(viewModel);
    }

    // POST: /Inventario/RegistrarMovimiento
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarMovimiento(
        [Bind(Prefix = "Formulario")] MovimientoFormViewModel formulario,
        string? buscar,
        string filtro = "todos",
        int pagina = 1)
    {
        if (!ModelState.IsValid)
        {
            return await MostrarConErroresAsync(buscar, filtro, pagina, formulario);
        }

        var usuario = await _userManager.GetUserAsync(User);

        if (usuario == null)
        {
            return Challenge();
        }

        await using var transaccion = await _context.Database.BeginTransactionAsync();

        try
        {
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p =>
                    p.Producto_Id == formulario.Producto_Id &&
                    p.Estado_Id == 1);

            if (producto == null)
            {
                ModelState.AddModelError(
                    "Formulario.Producto_Id",
                    "El producto no existe o está archivado.");

                return await MostrarConErroresAsync(buscar, filtro, pagina, formulario);
            }

            int cantidad = formulario.Cantidad!.Value;
            int stockAnterior = producto.Stock;
            int stockNuevo = formulario.Tipo == TiposMovimiento.Entrada
                ? stockAnterior + cantidad
                : stockAnterior - cantidad;

            // Regla del negocio: el inventario nunca puede quedar negativo.
            if (stockNuevo < 0)
            {
                ModelState.AddModelError(
                    "Formulario.Cantidad",
                    $"No hay suficiente stock: quedan {stockAnterior} en bodega ({producto.Unidad.ToLower()}).");

                return await MostrarConErroresAsync(buscar, filtro, pagina, formulario);
            }

            producto.Stock = stockNuevo;

            _context.MovimientosInventario.Add(new MovimientoInventario
            {
                Producto_Id = producto.Producto_Id,
                Tipo = formulario.Tipo,
                Cantidad = cantidad,
                Stock_Anterior = stockAnterior,
                Stock_Nuevo = stockNuevo,
                Nota = formulario.Nota!.Trim(),
                Usuario_Id = usuario.Id,
                Fecha = DateTime.Now
            });

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            _logger.LogInformation(
                "Movimiento de inventario: {Tipo} de {Cantidad} unidades de {Producto} (stock {Antes} -> {Despues}) por {Usuario}.",
                formulario.Tipo,
                cantidad,
                producto.Codigo,
                stockAnterior,
                stockNuevo,
                usuario.Email);

            TempData["SuccessMessage"] =
                $"Movimiento guardado. {producto.Nombre} quedó con {stockNuevo} en bodega.";

            return RedirectToAction(nameof(Index), new
            {
                buscar,
                filtro,
                pagina,
                productoId = producto.Producto_Id
            });
        }
        catch (Exception ex)
        {
            await transaccion.RollbackAsync();

            _logger.LogError(ex, "Error al registrar un movimiento de inventario.");

            ModelState.AddModelError(
                string.Empty,
                "No se pudo guardar el movimiento. Intente de nuevo.");

            return await MostrarConErroresAsync(buscar, filtro, pagina, formulario);
        }
    }

    private async Task<IActionResult> MostrarConErroresAsync(
        string? buscar,
        string filtro,
        int pagina,
        MovimientoFormViewModel formulario)
    {
        var viewModel = await ConstruirIndexAsync(buscar, filtro, pagina, formulario);

        return View(nameof(Index), viewModel);
    }

    // Arma el listado con filtros y paginación, los productos del formulario
    // y los últimos movimientos.
    private async Task<InventarioIndexViewModel> ConstruirIndexAsync(
        string? buscar,
        string filtro,
        int pagina,
        MovimientoFormViewModel formulario)
    {
        if (filtro != "bajo" && filtro != "agotado")
        {
            filtro = "todos";
        }

        var activos = _context.Productos
            .AsNoTracking()
            .Where(p => p.Estado_Id == 1);

        var query = activos;
        var filtros = new Dictionary<string, string> { ["filtro"] = filtro };

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();

            query = query.Where(p =>
                p.Nombre.Contains(termino) ||
                p.Codigo.Contains(termino) ||
                (p.Ubicacion != null && p.Ubicacion.Contains(termino)));

            filtros["buscar"] = termino;
        }

        if (filtro == "bajo")
        {
            query = query.Where(p => p.Stock > 0 && p.Stock <= p.Stock_Minimo);
        }
        else if (filtro == "agotado")
        {
            query = query.Where(p => p.Stock == 0);
        }

        var total = await query.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        var productos = await query
            // Primero lo que necesita atención: agotados, luego bajo el mínimo.
            .OrderBy(p => p.Stock == 0 ? 0 : (p.Stock <= p.Stock_Minimo ? 1 : 2))
            .ThenBy(p => p.Nombre)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(p => new InventarioProductoViewModel
            {
                Producto_Id = p.Producto_Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Unidad = p.Unidad,
                Ubicacion = p.Ubicacion,
                Stock = p.Stock,
                Stock_Minimo = p.Stock_Minimo
            })
            .ToListAsync();

        var productosFormulario = await activos
            .OrderBy(p => p.Nombre)
            .Select(p => new InventarioProductoViewModel
            {
                Producto_Id = p.Producto_Id,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Unidad = p.Unidad,
                Ubicacion = p.Ubicacion,
                Stock = p.Stock,
                Stock_Minimo = p.Stock_Minimo
            })
            .ToListAsync();

        var ultimosMovimientos = await _context.MovimientosInventario
            .AsNoTracking()
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Movimiento_Id)
            .Take(CantidadUltimosMovimientos)
            .Select(m => new MovimientoResumenViewModel
            {
                Fecha = m.Fecha,
                Tipo = m.Tipo,
                Cantidad = m.Cantidad,
                Stock_Anterior = m.Stock_Anterior,
                Stock_Nuevo = m.Stock_Nuevo,
                Producto = m.Producto!.Nombre,
                Usuario = m.Usuario!.Nombre,
                Nota = m.Nota,
                Pedido_Id = m.Pedido_Id
            })
            .ToListAsync();

        return new InventarioIndexViewModel
        {
            Productos = productos,
            Buscar = buscar,
            Filtro = filtro,
            TotalBajoMinimo = await activos.CountAsync(p => p.Stock > 0 && p.Stock <= p.Stock_Minimo),
            TotalAgotados = await activos.CountAsync(p => p.Stock == 0),
            Paginacion = new PaginacionViewModel
            {
                PaginaActual = pagina,
                TamanoPagina = TamanoPagina,
                TotalRegistros = total,
                Filtros = filtros
            },
            ProductosFormulario = productosFormulario,
            Formulario = formulario,
            UltimosMovimientos = ultimosMovimientos
        };
    }
}
