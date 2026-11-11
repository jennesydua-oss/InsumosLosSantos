using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.ViewModels.Api;

namespace TiendaMVC.Services;

/// <summary>Importes de una línea ya redondeados.</summary>
public record ImportesLinea(
    decimal Descuento,
    decimal Subtotal,
    decimal Impuesto,
    decimal Total);

/// <summary>
/// Cálculo de totales de un pedido (subtotal, impuestos y total).
/// Lo usan la API de cálculo en vivo y PedidosController al guardar,
/// así el total que ve el usuario es el mismo que se persiste.
/// (Principio de responsabilidad única: la regla de cálculo vive en un solo lugar.)
/// </summary>
public interface ICalculadoraPedidos
{
    ImportesLinea CalcularLinea(
        decimal precioUnitario,
        decimal porcentajeImpuesto,
        int cantidad,
        decimal porcentajeDescuento);

    Task<CalculoPedidoResponse> CalcularAsync(IReadOnlyList<LineaCalculoRequest> lineas);
}

public class CalculadoraPedidos : ICalculadoraPedidos
{
    private readonly TiendaContext _context;

    public CalculadoraPedidos(TiendaContext context)
    {
        _context = context;
    }

    // Regla de negocio:
    //   bruto     = precio * cantidad
    //   subtotal  = bruto - (bruto * %descuento)   (el descuento va antes del IVA)
    //   impuesto  = subtotal * %IVA
    //   total     = subtotal + impuesto
    public ImportesLinea CalcularLinea(
        decimal precioUnitario,
        decimal porcentajeImpuesto,
        int cantidad,
        decimal porcentajeDescuento)
    {
        decimal importeBruto = precioUnitario * cantidad;

        decimal importeDescuento = importeBruto * (porcentajeDescuento / 100m);

        decimal subtotal = Math.Round(
            importeBruto - importeDescuento,
            2,
            MidpointRounding.AwayFromZero);

        decimal impuesto = Math.Round(
            subtotal * (porcentajeImpuesto / 100m),
            2,
            MidpointRounding.AwayFromZero);

        return new ImportesLinea(
            Math.Round(importeDescuento, 2, MidpointRounding.AwayFromZero),
            subtotal,
            impuesto,
            subtotal + impuesto);
    }

    // Calcula todas las líneas usando precios, impuestos y descuentos de la base
    // (nunca los valores que manda el navegador). Lanza ArgumentException si
    // algún producto o descuento no existe o está archivado.
    public async Task<CalculoPedidoResponse> CalcularAsync(IReadOnlyList<LineaCalculoRequest> lineas)
    {
        var idsProductos = lineas.Select(l => l.ProductoId).Distinct().ToList();

        var idsDescuentos = lineas
            .Where(l => l.DescuentoId.HasValue)
            .Select(l => l.DescuentoId!.Value)
            .Distinct()
            .ToList();

        var productos = await _context.Productos
            .Where(p => idsProductos.Contains(p.Producto_Id) && p.Estado_Id == 1)
            .ToDictionaryAsync(p => p.Producto_Id);

        var descuentos = await _context.Descuentos
            .Where(d => idsDescuentos.Contains(d.Descuento_Id) && d.Estado_Id == 1)
            .ToDictionaryAsync(d => d.Descuento_Id);

        var resultado = new CalculoPedidoResponse();

        foreach (var linea in lineas)
        {
            if (!productos.TryGetValue(linea.ProductoId, out var producto))
            {
                throw new ArgumentException(
                    $"El producto {linea.ProductoId} no existe o está archivado.");
            }

            decimal porcentajeDescuento = 0;

            if (linea.DescuentoId.HasValue)
            {
                if (!descuentos.TryGetValue(linea.DescuentoId.Value, out var descuento))
                {
                    throw new ArgumentException(
                        $"El descuento {linea.DescuentoId} no existe o está archivado.");
                }

                porcentajeDescuento = descuento.Porcentaje;
            }

            var importes = CalcularLinea(
                producto.Precio,
                producto.Impuesto,
                linea.Cantidad,
                porcentajeDescuento);

            resultado.Lineas.Add(new LineaCalculoResponse
            {
                ProductoId = producto.Producto_Id,
                Cantidad = linea.Cantidad,
                PrecioUnitario = producto.Precio,
                PorcentajeImpuesto = producto.Impuesto,
                PorcentajeDescuento = porcentajeDescuento,
                Descuento = importes.Descuento,
                Subtotal = importes.Subtotal,
                Impuesto = importes.Impuesto,
                Total = importes.Total,
                Stock = producto.Stock,
                StockSuficiente = producto.Stock >= linea.Cantidad
            });

            resultado.Subtotal += importes.Subtotal;
            resultado.Impuestos += importes.Impuesto;
        }

        resultado.Subtotal = Math.Round(resultado.Subtotal, 2);
        resultado.Impuestos = Math.Round(resultado.Impuestos, 2);
        resultado.Total = resultado.Subtotal + resultado.Impuestos;

        return resultado;
    }
}
