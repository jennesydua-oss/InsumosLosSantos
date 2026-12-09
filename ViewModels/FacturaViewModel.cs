using TiendaMVC.Models;

namespace TiendaMVC.ViewModels;

// Desglose completo de la factura de un pedido.
// Usa los valores guardados al momento de la venta (precio, IVA y total de cada línea).
public class FacturaViewModel
{
    public Pedido Pedido { get; set; } = null!;

    public List<FacturaLinea> Lineas { get; set; } = new();

    // Suma de precio x cantidad, antes de descuentos.
    public decimal TotalBruto { get; set; }

    public decimal TotalDescuentoPorcentaje { get; set; }

    public decimal TotalDescuentoFijo { get; set; }

    public decimal TotalDescuentos => TotalDescuentoPorcentaje + TotalDescuentoFijo;

    // IVA agrupado por tarifa (1 %, 13 %...).
    public List<FacturaImpuesto> Impuestos { get; set; } = new();

    public int TotalUnidades { get; set; }

    // Contado o crédito, según el cliente.
    public string CondicionVenta { get; set; } = "Contado";

    public DateTime? FechaVencimiento { get; set; }

    public static FacturaViewModel Desde(Pedido pedido)
    {
        var factura = new FacturaViewModel { Pedido = pedido };

        foreach (var detalle in pedido.Detalles.OrderBy(d => d.Detalle_Pedido_Id))
        {
            decimal bruto = detalle.Precio_Unidad * detalle.Cantidad;

            // El total guardado ya trae el IVA; se separa el subtotal y el impuesto.
            decimal subtotal = Math.Round(
                detalle.Total / (1 + detalle.Porcentaje_Impuesto / 100m), 2, MidpointRounding.AwayFromZero);
            decimal impuesto = detalle.Total - subtotal;

            // Lo que se rebajó en total y cuánto fue por porcentaje o monto fijo.
            decimal descuentoTotal = Math.Max(0, bruto - subtotal);
            decimal porcentaje = detalle.Descuento?.Porcentaje ?? 0;
            decimal porPorcentaje = Math.Min(
                descuentoTotal, Math.Round(bruto * porcentaje / 100m, 2, MidpointRounding.AwayFromZero));
            decimal fijo = descuentoTotal - porPorcentaje;

            // Ignorar diferencias de redondeo de céntimos.
            if (fijo < 0.5m)
            {
                porPorcentaje = descuentoTotal;
                fijo = 0;
            }

            factura.Lineas.Add(new FacturaLinea
            {
                Codigo = detalle.Producto?.Codigo ?? "",
                Producto = detalle.Producto?.Nombre ?? "Producto",
                Unidad = detalle.Producto?.Unidad ?? "",
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.Precio_Unidad,
                Bruto = bruto,
                DescuentoNombre = porcentaje > 0 ? detalle.Descuento?.Nombre : null,
                DescuentoPorcentaje = porcentaje,
                DescuentoPorPorcentaje = porPorcentaje,
                DescuentoFijo = fijo,
                Subtotal = subtotal,
                PorcentajeImpuesto = detalle.Porcentaje_Impuesto,
                Impuesto = impuesto,
                Total = detalle.Total
            });

            factura.TotalBruto += bruto;
            factura.TotalDescuentoPorcentaje += porPorcentaje;
            factura.TotalDescuentoFijo += fijo;
            factura.TotalUnidades += detalle.Cantidad;
        }

        factura.Impuestos = factura.Lineas
            .GroupBy(l => l.PorcentajeImpuesto)
            .OrderBy(g => g.Key)
            .Select(g => new FacturaImpuesto
            {
                Porcentaje = g.Key,
                Base = g.Sum(l => l.Subtotal),
                Monto = g.Sum(l => l.Impuesto)
            })
            .ToList();

        int dias = pedido.Cliente?.Dias_Credito ?? 0;

        if (dias > 0)
        {
            factura.CondicionVenta = $"Crédito a {dias} días";
            factura.FechaVencimiento = pedido.Fecha.Date.AddDays(dias);
        }

        return factura;
    }
}

public class FacturaLinea
{
    public string Codigo { get; set; } = "";

    public string Producto { get; set; } = "";

    public string Unidad { get; set; } = "";

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Bruto { get; set; }

    public string? DescuentoNombre { get; set; }

    public decimal DescuentoPorcentaje { get; set; }

    public decimal DescuentoPorPorcentaje { get; set; }

    public decimal DescuentoFijo { get; set; }

    public decimal DescuentoTotal => DescuentoPorPorcentaje + DescuentoFijo;

    public decimal Subtotal { get; set; }

    public decimal PorcentajeImpuesto { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }
}

public class FacturaImpuesto
{
    public decimal Porcentaje { get; set; }

    // Monto sobre el que se cobra el IVA.
    public decimal Base { get; set; }

    public decimal Monto { get; set; }
}
