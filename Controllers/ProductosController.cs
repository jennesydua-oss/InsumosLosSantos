
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.ViewModels;

namespace TiendaMVC.Controllers;

// Solamente los usuarios autenticados con alguno de estos roles
// pueden acceder al controlador.
[Authorize(Roles = "Administrador,Ventas,Operaciones")]

public class ProductosController : Controller
{
    // Cantidad de productos por página en el listado.
    private const int TamanoPagina = 5;

    private readonly TiendaContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ProductosController> _logger;

    public ProductosController(
        TiendaContext context,
        IWebHostEnvironment env,
        ILogger<ProductosController> logger)
    {
        _context = context;
        _env = env;
        _logger = logger;
    }

    // ADMIN, VENTAS Y OPERACIONES.
    // Listado con filtros y paginación.
    // seleccionado: producto que se muestra en la ficha.
    public async Task<IActionResult> Index(
        string? buscar,
        int? categoriaId,
        int estadoId = 1,
        int pagina = 1,
        int? seleccionado = null)
    {
        var query = _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Estado)
            .AsQueryable();

        var filtros = new Dictionary<string, string>();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();

            query = query.Where(p =>
                p.Nombre.Contains(termino) ||
                p.Codigo.Contains(termino) ||
                p.Categoria!.Nombre.Contains(termino));

            filtros["buscar"] = termino;
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(p => p.Categoria_Id == categoriaId.Value);
            filtros["categoriaId"] = categoriaId.Value.ToString();
        }

        if (estadoId != 0)
        {
            query = query.Where(p => p.Estado_Id == estadoId);
        }

        filtros["estadoId"] = estadoId.ToString();

        var total = await query.CountAsync();
        var totalPaginas = (int)Math.Ceiling(total / (double)TamanoPagina);

        if (pagina > totalPaginas)
        {
            pagina = totalPaginas;
        }

        if (pagina < 1)
        {
            pagina = 1;
        }

        var productos = await query
            .OrderBy(p => p.Nombre)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .ToListAsync();

        var viewModel = new ProductoIndexViewModel
        {
            Productos = productos,
            Buscar = buscar,
            CategoriaId = categoriaId,
            EstadoId = estadoId,
            Categorias = await ObtenerCategoriasAsync(categoriaId),
            Estados = ObtenerFiltroEstados(estadoId),
            Paginacion = new PaginacionViewModel
            {
                PaginaActual = pagina,
                TamanoPagina = TamanoPagina,
                TotalRegistros = total,
                Filtros = filtros
            }
        };

        // Producto de la ficha (si no hay, el primero de la lista).
        viewModel.Seleccionado = seleccionado.HasValue
            ? await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Estado)
                .FirstOrDefaultAsync(p => p.Producto_Id == seleccionado.Value)
            : productos.FirstOrDefault();

        viewModel.TotalCategorias = await _context.Categorias.CountAsync(c => c.Estado_Id == 1);

        // Búsqueda AJAX.
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("_Lista", viewModel);
        }

        return View(viewModel);
    }

    // La búsqueda para Pedidos ahora está en Api/ProductosApiController.

    // ADMIN, VENTAS Y OPERACIONES.
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Estado)
            .FirstOrDefaultAsync(p => p.Producto_Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        return View(producto);
    }

    // SOLAMENTE ADMIN.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create()
    {
        return View(await BuildViewModelAsync(new Producto
        {
            Estado_Id = 1,
            Impuesto = 1.00m
        }));
    }

    // SOLAMENTE ADMIN.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoFormViewModel viewModel)
    {
        if (await _context.Productos.AnyAsync(
            p => p.Codigo == viewModel.Producto.Codigo))
        {
            ModelState.AddModelError(
                "Producto.Codigo",
                "Ya existe un producto con ese código.");
        }

        // La foto es obligatoria al crear.
        if (viewModel.ImagenArchivo is null || viewModel.ImagenArchivo.Length == 0)
        {
            ModelState.AddModelError(
                "ImagenArchivo",
                "Subí una foto del producto.");
        }

        ValidarImagen(viewModel.ImagenArchivo);

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Producto));
        }

        if (viewModel.ImagenArchivo is not null &&
            viewModel.ImagenArchivo.Length > 0)
        {
            viewModel.Producto.Imagen =
                await GuardarImagenAsync(viewModel.ImagenArchivo);
        }

        _context.Add(viewModel.Producto);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Producto creado: {Codigo} - {Nombre} por {Usuario}.",
            viewModel.Producto.Codigo,
            viewModel.Producto.Nombre,
            User.Identity?.Name);

        TempData["SuccessMessage"] = "Producto creado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // SOLAMENTE ADMIN.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);

        if (producto is null)
        {
            return NotFound();
        }

        return View(await BuildViewModelAsync(producto));
    }

    // SOLAMENTE ADMIN.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ProductoFormViewModel viewModel)
    {
        if (id != viewModel.Producto.Producto_Id)
        {
            return NotFound();
        }

        if (await _context.Productos.AnyAsync(
            p => p.Codigo == viewModel.Producto.Codigo &&
                 p.Producto_Id != id))
        {
            ModelState.AddModelError(
                "Producto.Codigo",
                "Ya existe otro producto con ese código.");
        }

        ValidarImagen(viewModel.ImagenArchivo);

        if (!ModelState.IsValid)
        {
            return View(await BuildViewModelAsync(viewModel.Producto));
        }

        var productoDb = await _context.Productos.FindAsync(id);

        if (productoDb is null)
        {
            return NotFound();
        }

        productoDb.Nombre = viewModel.Producto.Nombre;
        productoDb.Codigo = viewModel.Producto.Codigo;
        productoDb.Categoria_Id = viewModel.Producto.Categoria_Id;
        productoDb.Unidad = viewModel.Producto.Unidad;
        productoDb.Precio = viewModel.Producto.Precio;
        productoDb.Impuesto = viewModel.Producto.Impuesto;
        productoDb.Stock = viewModel.Producto.Stock;
        productoDb.Stock_Minimo = viewModel.Producto.Stock_Minimo;
        productoDb.Ubicacion = viewModel.Producto.Ubicacion;
        productoDb.Estado_Id = viewModel.Producto.Estado_Id;

        if (viewModel.ImagenArchivo is not null &&
            viewModel.ImagenArchivo.Length > 0)
        {
            productoDb.Imagen =
                await GuardarImagenAsync(viewModel.ImagenArchivo);
        }
        else if (viewModel.QuitarImagen)
        {
            // Quitar la foto actual.
            productoDb.Imagen = null;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Producto actualizado: {Codigo} por {Usuario}.",
            productoDb.Codigo,
            User.Identity?.Name);

        TempData["SuccessMessage"] = "Producto actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // SOLAMENTE ADMIN.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CambiarPrecio(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);

        if (producto is null)
        {
            return NotFound();
        }

        return View(new PrecioViewModel
        {
            Producto_Id = producto.Producto_Id,
            Nombre = producto.Nombre,
            PrecioActual = producto.Precio,
            PrecioNuevo = producto.Precio
        });
    }

    // SOLAMENTE ADMIN.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarPrecio(PrecioViewModel viewModel)
    {
        var producto = await _context.Productos.FindAsync(
            viewModel.Producto_Id);

        if (producto is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            viewModel.Nombre = producto.Nombre;
            viewModel.PrecioActual = producto.Precio;

            return View(viewModel);
        }

        var precioAnterior = producto.Precio;
        producto.Precio = viewModel.PrecioNuevo;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Precio de {Codigo} cambiado de {Antes} a {Despues} por {Usuario}.",
            producto.Codigo,
            precioAnterior,
            producto.Precio,
            User.Identity?.Name);

        TempData["SuccessMessage"] =
            $"Precio de {producto.Nombre} actualizado.";

        return RedirectToAction(
            nameof(Details),
            new { id = producto.Producto_Id });
    }

    // SOLAMENTE ADMIN.
    // Los productos se archivan para conservar el historial.
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Archivar(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Producto_Id == id);

        if (producto is null)
        {
            return NotFound();
        }

        return View(producto);
    }

    // SOLAMENTE ADMIN.
    [HttpPost, ActionName("Archivar")]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ArchivarConfirmado(int id)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto is null)
        {
            return RedirectToAction(nameof(Index));
        }

        producto.Estado_Id = 2;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Producto archivado: {Codigo} por {Usuario}.",
            producto.Codigo,
            User.Identity?.Name);

        TempData["SuccessMessage"] = $"Archivaste {producto.Nombre}.";

        return RedirectToAction(nameof(Index));
    }

    // SOLAMENTE ADMIN.
    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restaurar(int id)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto is null)
        {
            return NotFound();
        }

        producto.Estado_Id = 1;

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Producto restaurado: {Codigo} por {Usuario}.",
            producto.Codigo,
            User.Identity?.Name);

        TempData["SuccessMessage"] = $"Restauraste {producto.Nombre}.";

        return RedirectToAction(nameof(Details), new { id });
    }

    private void ValidarImagen(IFormFile? archivo)
    {
        if (archivo is null || archivo.Length == 0)
        {
            return;
        }

        var extension = Path.GetExtension(archivo.FileName)
            .ToLowerInvariant();

        if (extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png")
        {
            ModelState.AddModelError(
                "ImagenArchivo",
                "La foto debe ser JPG o PNG.");
        }
        else if (archivo.Length > 2 * 1024 * 1024)
        {
            ModelState.AddModelError(
                "ImagenArchivo",
                "La foto no puede pesar más de 2 MB.");
        }
    }

    // Guarda la foto dentro de la base de datos (como texto base64).
    // Así se ve en todas las compus y en Render, aunque se actualice la app.
    private async Task<string> GuardarImagenAsync(IFormFile archivo)
    {
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var tipo = extension == ".png" ? "image/png" : "image/jpeg";

        using var memoria = new MemoryStream();
        await archivo.CopyToAsync(memoria);

        return $"data:{tipo};base64,{Convert.ToBase64String(memoria.ToArray())}";
    }

    // Devuelve la foto del producto guardada en la base de datos.
    [HttpGet]
    public async Task<IActionResult> Foto(int id)
    {
        var imagen = await _context.Productos
            .Where(p => p.Producto_Id == id)
            .Select(p => p.Imagen)
            .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(imagen) || !imagen.StartsWith("data:"))
        {
            return NotFound();
        }

        // Formato: data:image/png;base64,XXXX
        var coma = imagen.IndexOf(',');
        var tipo = imagen[5..imagen.IndexOf(';')];
        var bytes = Convert.FromBase64String(imagen[(coma + 1)..]);

        Response.Headers.CacheControl = "private, max-age=86400";

        return File(bytes, tipo);
    }

    private async Task<ProductoFormViewModel> BuildViewModelAsync(
        Producto producto)
    {
        return new ProductoFormViewModel
        {
            Producto = producto,
            Categorias = await ObtenerCategoriasAsync(null),
            Estados = await ObtenerEstadosAsync(null),
            Impuestos =
            [
                new SelectListItem
                {
                    Value = "1.00",
                    Text = "IVA 1 % (insumo agropecuario)"
                },
                new SelectListItem
                {
                    Value = "13.00",
                    Text = "IVA 13 %"
                }
            ]
        };
    }

    private async Task<List<SelectListItem>> ObtenerCategoriasAsync(
        int? seleccionada)
    {
        var categorias = await _context.Categorias
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return categorias.Select(c => new SelectListItem
        {
            Value = c.Categoria_Id.ToString(),
            Text = c.Nombre,
            Selected = c.Categoria_Id == seleccionada
        }).ToList();
    }

    private async Task<List<SelectListItem>> ObtenerEstadosAsync(
        int? seleccionado)
    {
        var estados = await _context.Estados
            .OrderBy(e => e.Estado_Id)
            .ToListAsync();

        return estados.Select(e => new SelectListItem
        {
            Value = e.Estado_Id.ToString(),
            Text = e.Nombre,
            Selected = e.Estado_Id == seleccionado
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
