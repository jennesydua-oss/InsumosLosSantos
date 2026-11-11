using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;

namespace TiendaMVC.Controllers.Api;

/// <summary>
/// API de apoyo para la búsqueda de productos en vivo (autosuggest) de Pedidos.
/// Solo usuarios autenticados: sin sesión responde 401.
/// </summary>
[ApiController]
[Route("api/productos")]
[Authorize]
public class ProductosApiController : ControllerBase
{
    private const int MaximoResultados = 10;

    private readonly TiendaContext _context;
    private readonly ILogger<ProductosApiController> _logger;

    public ProductosApiController(
        TiendaContext context,
        ILogger<ProductosApiController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET /api/productos/buscar?q=abono
    // Devuelve hasta 10 productos activos cuyo nombre o código contenga el texto.
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return Ok(Array.Empty<object>());
        }

        var termino = q.Trim();

        var productos = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Estado_Id == 1 &&
                        (p.Nombre.Contains(termino) || p.Codigo.Contains(termino)))
            .OrderBy(p => p.Nombre)
            .Take(MaximoResultados)
            .Select(p => new
            {
                id = p.Producto_Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                unidad = p.Unidad,
                precio = p.Precio,
                impuesto = p.Impuesto,
                stock = p.Stock
            })
            .ToListAsync();

        _logger.LogDebug(
            "Búsqueda de productos '{Termino}': {Cantidad} resultados.",
            termino,
            productos.Count);

        return Ok(productos);
    }
}
