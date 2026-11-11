using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaMVC.Services;
using TiendaMVC.ViewModels.Api;

namespace TiendaMVC.Controllers.Api;

/// <summary>
/// API de apoyo para calcular los totales de un pedido en tiempo real.
/// Solo usuarios autenticados: sin sesión responde 401.
/// </summary>
[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosApiController : ControllerBase
{
    private const int MaximoLineas = 100;

    private readonly ICalculadoraPedidos _calculadora;
    private readonly ILogger<PedidosApiController> _logger;

    public PedidosApiController(
        ICalculadoraPedidos calculadora,
        ILogger<PedidosApiController> logger)
    {
        _calculadora = calculadora;
        _logger = logger;
    }

    // POST /api/pedidos/calcular
    // Cuerpo: [{ "productoId": 1, "cantidad": 2, "descuentoId": null }, ...]
    // Respuesta: { subtotal, impuestos, total, lineas: [...] }
    [HttpPost("calcular")]
    public async Task<ActionResult<CalculoPedidoResponse>> Calcular(
        [FromBody] List<LineaCalculoRequest>? lineas)
    {
        if (lineas == null || lineas.Count == 0)
        {
            return Ok(new CalculoPedidoResponse());
        }

        if (lineas.Count > MaximoLineas)
        {
            return BadRequest(new { mensaje = $"Un pedido admite como máximo {MaximoLineas} líneas." });
        }

        if (lineas.Any(l => l.ProductoId <= 0 || l.Cantidad <= 0))
        {
            return BadRequest(new { mensaje = "Cada línea necesita un producto y una cantidad mayor que cero." });
        }

        try
        {
            var resultado = await _calculadora.CalcularAsync(lineas);
            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Cálculo de pedido rechazado: {Motivo}", ex.Message);
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
