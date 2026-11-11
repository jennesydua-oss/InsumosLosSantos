
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;

namespace TiendaMVC.Controllers;

[Authorize(Roles = "Administrador,Ventas,Operaciones")]

public class PedidosController : Controller
{
    private readonly TiendaContext _context;
    private readonly UserManager<Usuario> _userManager;

    public PedidosController(
        TiendaContext context,
        UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Pedidos
    // Los tres roles pueden consultar los pedidos.
    public async Task<IActionResult> Index()
    {
        var pedidos = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Usuario)
            .Include(p => p.Estado)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();

        return View(pedidos);
    }

    // GET: Pedidos/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Usuario)
            .Include(p => p.Estado)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Producto)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Descuento)
            .FirstOrDefaultAsync(p => p.Pedido_Id == id);

        if (pedido == null)
            return NotFound();

        return View(pedido);
    }

    // GET: Pedidos/Create
    // Solo Admin y Ventas pueden crear pedidos.
    [Authorize(Roles = "Administrador,Ventas")]
    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();

        return View(new PedidoCreateViewModel());
    }

    // POST: Pedidos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Administrador,Ventas")]
    public async Task<IActionResult> Create(PedidoCreateViewModel model)
    {
        if (model.Lineas == null || model.Lineas.Count == 0)
        {
            ModelState.AddModelError("", "Debe agregar al menos un producto.");
        }

        if (model.Lineas != null)
        {
            foreach (var linea in model.Lineas)
            {
                if (linea.Producto_Id <= 0)
                    ModelState.AddModelError("", "Debe seleccionar un producto.");

                if (linea.Cantidad <= 0)
                    ModelState.AddModelError("", "Las cantidades deben ser mayores que cero.");
            }
        }

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(model);
            return View(model);
        }

        // Obtener el usuario autenticado.
        var usuario = await _userManager.GetUserAsync(User);

        if (usuario == null || usuario.Estado_Id != 1)
        {
            ModelState.AddModelError("", "No se pudo identificar un usuario activo.");
            await CargarListasAsync(model);
            return View(model);
        }

        // Verificar que el cliente exista y esté activo.
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c =>
                c.Cliente_Id == model.Cliente_Id &&
                c.Estado_Id == 1);

        if (cliente == null)
        {
            ModelState.AddModelError(
                nameof(model.Cliente_Id),
                "El cliente seleccionado no existe o está archivado.");

            await CargarListasAsync(model);
            return View(model);
        }

        // Evitar líneas sin producto o cantidades inválidas.
        if (model.Lineas.Any(l => l.Producto_Id <= 0 || l.Cantidad <= 0))
        {
            ModelState.AddModelError("", "Revise los productos y las cantidades.");
            await CargarListasAsync(model);
            return View(model);
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var detalles = new List<DetallePedido>();

            decimal subtotal = 0;
            decimal impuestos = 0;

            foreach (var linea in model.Lineas)
            {
                // Consultar el producto desde la base de datos.
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p =>
                        p.Producto_Id == linea.Producto_Id &&
                        p.Estado_Id == 1);

                if (producto == null)
                {
                    ModelState.AddModelError(
                        "",
                        $"El producto con ID {linea.Producto_Id} no existe o está archivado.");

                    await transaction.RollbackAsync();
                    await CargarListasAsync(model);
                    return View(model);
                }

                if (producto.Stock < linea.Cantidad)
                {
                    ModelState.AddModelError(
                        "",
                        $"Inventario insuficiente para el producto {producto.Nombre}. Stock disponible: {producto.Stock}.");

                    await transaction.RollbackAsync();
                    await CargarListasAsync(model);
                    return View(model);
                }

                // Consultar el descuento seleccionado.
                Descuento? descuento = null;

                if (linea.Descuento_Id.HasValue)
                {
                    descuento = await _context.Descuentos
                        .FirstOrDefaultAsync(d =>
                            d.Descuento_Id == linea.Descuento_Id.Value &&
                            d.Estado_Id == 1);

                    if (descuento == null)
                    {
                        ModelState.AddModelError(
                            "",
                            "Uno de los descuentos seleccionados no existe o está archivado.");

                        await transaction.RollbackAsync();
                        await CargarListasAsync(model);
                        return View(model);
                    }
                }

                // Calcular los importes usando los valores reales de SQL Server.
                decimal precioUnitario = producto.Precio;
                decimal porcentajeImpuesto = producto.Impuesto;
                decimal porcentajeDescuento = descuento?.Porcentaje ?? 0;

                decimal importeBruto = precioUnitario * linea.Cantidad;

                decimal importeDescuento = importeBruto *
                    (porcentajeDescuento / 100m);

                decimal importeNeto = Math.Round(
                    importeBruto - importeDescuento,
                    2,
                    MidpointRounding.AwayFromZero);

                decimal impuestoLinea = Math.Round(
                    importeNeto * (porcentajeImpuesto / 100m),
                    2,
                    MidpointRounding.AwayFromZero);

                decimal totalLinea = importeNeto + impuestoLinea;

                subtotal += importeNeto;
                impuestos += impuestoLinea;

                // Guardar los valores históricos de la venta.
                detalles.Add(new DetallePedido
                {
                    Producto_Id = producto.Producto_Id,
                    Cantidad = linea.Cantidad,
                    Precio_Unidad = precioUnitario,
                    Descuento_Id = descuento?.Descuento_Id,
                    Porcentaje_Impuesto = porcentajeImpuesto,
                    Total = totalLinea,
                    Estado_Id = 1
                });

                // Descontar las unidades del inventario.
                producto.Stock -= linea.Cantidad;
            }

            subtotal = Math.Round(subtotal, 2);
            impuestos = Math.Round(impuestos, 2);

            var pedido = new Pedido
            {
                Cliente_Id = cliente.Cliente_Id,
                Usuario_Id = usuario.Id,
                Fecha = DateTime.Now,
                Subtotal = subtotal,
                Impuestos = impuestos,
                Total = subtotal + impuestos,
                Estado_Id = 1,
                Detalles = detalles
            };

            _context.Pedidos.Add(pedido);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Mensaje"] = "El pedido se registró correctamente.";

            return RedirectToAction(
                nameof(Details),
                new { id = pedido.Pedido_Id });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            Console.WriteLine("ERROR AL REGISTRAR PEDIDO:");
            Console.WriteLine(ex.ToString());

            ModelState.AddModelError(
                "",
                "Error al registrar pedido: " + ex.GetBaseException().Message);

            await CargarListasAsync(model);
            return View(model);
        }
    }

    // Cargar clientes y descuentos disponibles.
    private async Task CargarListasAsync(
        PedidoCreateViewModel? model = null)
    {
        var clientes = await _context.Clientes
            .Where(c => c.Estado_Id == 1)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        var descuentos = await _context.Descuentos
            .Where(d => d.Estado_Id == 1)
            .OrderBy(d => d.Porcentaje)
            .ToListAsync();

        ViewBag.Clientes = new SelectList(
            clientes,
            "Cliente_Id",
            "Nombre",
            model?.Cliente_Id);

        // Se envían completos (no como SelectList) porque la vista necesita
        // el porcentaje de cada descuento para calcular los totales en vivo.
        ViewBag.Descuentos = descuentos;
    }
}
