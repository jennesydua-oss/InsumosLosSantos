
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.ViewModels;

namespace TiendaMVC.Controllers;

// Solamente usuarios autenticados con alguno de estos roles.
[Authorize(Roles = "Administrador,Ventas,Operaciones")]

public class ClientesController : Controller
{
    // Cantidad de clientes por página en el listado.
    private const int TamanoPagina = 5;

    // Zonas de Los Santos donde atiende el negocio.
    private static readonly string[] Zonas =
        ["Tarrazú", "Dota", "León Cortés"];

    private readonly TiendaContext _context;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(
        TiendaContext context,
        ILogger<ClientesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ADMIN, VENTAS Y OPERACIONES.
    // Listado con filtros y paginación.
    public async Task<IActionResult> Index(
        string? buscar,
        string? zona,
        int estadoId = 1,
        int pagina = 1)
    {
        var query = _context.Clientes
            .Include(c => c.Estado)
            .AsQueryable();

        var filtros = new Dictionary<string, string>();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();

            query = query.Where(c =>
                c.Nombre.Contains(termino) ||
                c.Cedula.Contains(termino) ||
                (c.Direccion != null &&
                 c.Direccion.Contains(termino)));

            filtros["buscar"] = termino;
        }

        if (!string.IsNullOrWhiteSpace(zona))
        {
            query = query.Where(c => c.Zona == zona);
            filtros["zona"] = zona;
        }

        if (estadoId != 0)
        {
            query = query.Where(c => c.Estado_Id == estadoId);
        }

        filtros["estadoId"] = estadoId.ToString();

        var total = await query.CountAsync();
        var totalPaginas =
            (int)Math.Ceiling(total / (double)TamanoPagina);

        if (pagina > totalPaginas)
        {
            pagina = totalPaginas;
        }

        if (pagina < 1)
        {
            pagina = 1;
        }

        var clientes = await query
            .OrderBy(c => c.Nombre)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .ToListAsync();

        var viewModel = new ClienteIndexViewModel
        {
            Clientes = clientes,
            Buscar = buscar,
            Zona = zona,
            EstadoId = estadoId,
            Zonas = ObtenerZonas(zona),
            Estados = ObtenerFiltroEstados(estadoId),
            Paginacion = new PaginacionViewModel
            {
                PaginaActual = pagina,
                TamanoPagina = TamanoPagina,
                TotalRegistros = total,
                Filtros = filtros
            }
        };

        // Búsqueda AJAX.
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("_Lista", viewModel);
        }

        return View(viewModel);
    }

    // ADMIN, VENTAS Y OPERACIONES.
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .Include(c => c.Estado)
            .Include(c => c.Descuento)
            .FirstOrDefaultAsync(c => c.Cliente_Id == id);

        if (cliente is null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    // ADMIN Y VENTAS.
    [Authorize(Roles = "Administrador,Ventas")]
    public async Task<IActionResult> Create()
    {
        return View(await BuildViewModelAsync(
            new Cliente
            {
                Estado_Id = 1,
                Dias_Credito = 30
            }));
    }

    // ADMIN Y VENTAS.
    [HttpPost]
    [Authorize(Roles = "Administrador,Ventas")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ClienteFormViewModel viewModel)
    {
        // La cédula no se puede repetir.
        if (await _context.Clientes.AnyAsync(
            c => c.Cedula == viewModel.Cliente.Cedula))
        {
            ModelState.AddModelError(
                "Cliente.Cedula",
                "Ya existe un cliente con esa cédula.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Cliente));
        }

        _context.Add(viewModel.Cliente);

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Cliente creado: {Cedula} - {Nombre} por {Usuario}.",
            viewModel.Cliente.Cedula,
            viewModel.Cliente.Nombre,
            User.Identity?.Name);

        TempData["SuccessMessage"] =
            "Cliente creado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ADMIN Y VENTAS.
    [Authorize(Roles = "Administrador,Ventas")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
        {
            return NotFound();
        }

        return View(await BuildViewModelAsync(cliente));
    }

    // ADMIN Y VENTAS.
    [HttpPost]
    [Authorize(Roles = "Administrador,Ventas")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ClienteFormViewModel viewModel)
    {
        if (id != viewModel.Cliente.Cliente_Id)
        {
            return NotFound();
        }

        if (await _context.Clientes.AnyAsync(
            c => c.Cedula == viewModel.Cliente.Cedula &&
                 c.Cliente_Id != id))
        {
            ModelState.AddModelError(
                "Cliente.Cedula",
                "Ya existe otro cliente con esa cédula.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Cliente));
        }

        var clienteDb = await _context.Clientes.FindAsync(id);

        if (clienteDb is null)
        {
            return NotFound();
        }

        // Reasignación manual de los campos editables.
        clienteDb.Nombre = viewModel.Cliente.Nombre;
        clienteDb.Cedula = viewModel.Cliente.Cedula;
        clienteDb.Zona = viewModel.Cliente.Zona;
        clienteDb.Direccion = viewModel.Cliente.Direccion;
        clienteDb.Telefono = viewModel.Cliente.Telefono;
        clienteDb.Contacto = viewModel.Cliente.Contacto;
        clienteDb.Correo = viewModel.Cliente.Correo;
        clienteDb.Limite_Credito = viewModel.Cliente.Limite_Credito;
        clienteDb.Dias_Credito = viewModel.Cliente.Dias_Credito;
        clienteDb.Descuento_Id = viewModel.Cliente.Descuento_Id;
        clienteDb.Estado_Id = viewModel.Cliente.Estado_Id;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Cliente actualizado: {Cedula} por {Usuario}.",
            clienteDb.Cedula,
            User.Identity?.Name);

        TempData["SuccessMessage"] =
            "Cliente actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // SOLAMENTE ADMIN.
    // Los clientes se archivan para conservar su historial.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Archivar(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Cliente_Id == id);

        if (cliente is null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    // SOLAMENTE ADMIN.
    [HttpPost, ActionName("Archivar")]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ArchivarConfirmado(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
        {
            return RedirectToAction(nameof(Index));
        }

        cliente.Estado_Id = 2;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Cliente archivado: {Cedula} por {Usuario}.",
            cliente.Cedula,
            User.Identity?.Name);

        TempData["SuccessMessage"] =
            $"Archivaste a {cliente.Nombre}.";

        return RedirectToAction(nameof(Index));
    }

    // SOLAMENTE ADMIN.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restaurar(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente is null)
        {
            return NotFound();
        }

        cliente.Estado_Id = 1;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Cliente restaurado: {Cedula} por {Usuario}.",
            cliente.Cedula,
            User.Identity?.Name);

        TempData["SuccessMessage"] =
            $"Restauraste a {cliente.Nombre}.";

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<ClienteFormViewModel> BuildViewModelAsync(
        Cliente cliente)
    {
        return new ClienteFormViewModel
        {
            Cliente = cliente,
            Zonas = ObtenerZonas(null),
            Descuentos = await ObtenerDescuentosAsync(),
            Estados = await ObtenerEstadosAsync()
        };
    }

    private static List<SelectListItem> ObtenerZonas(
        string? seleccionada)
    {
        return Zonas.Select(z => new SelectListItem
        {
            Value = z,
            Text = z,
            Selected = z == seleccionada
        }).ToList();
    }

    private async Task<List<SelectListItem>> ObtenerDescuentosAsync()
    {
        var descuentos = await _context.Descuentos
            .Where(d => d.Estado_Id == 1)
            .OrderBy(d => d.Nombre)
            .ToListAsync();

        return descuentos.Select(d => new SelectListItem
        {
            Value = d.Descuento_Id.ToString(),
            Text = $"{d.Nombre} ({d.Porcentaje:0.##} %)"
        }).ToList();
    }

    private async Task<List<SelectListItem>> ObtenerEstadosAsync()
    {
        var estados = await _context.Estados
            .OrderBy(e => e.Estado_Id)
            .ToListAsync();

        return estados.Select(e => new SelectListItem
        {
            Value = e.Estado_Id.ToString(),
            Text = e.Nombre
        }).ToList();
    }

    private static List<SelectListItem> ObtenerFiltroEstados(
        int seleccionado)
    {
        return
        [
            new SelectListItem
            {
                Value = "1",
                Text = "Activos",
                Selected = seleccionado == 1
            },
            new SelectListItem
            {
                Value = "2",
                Text = "Archivados",
                Selected = seleccionado == 2
            },
            new SelectListItem
            {
                Value = "0",
                Text = "Todos",
                Selected = seleccionado == 0
            }
        ];
    }
}
