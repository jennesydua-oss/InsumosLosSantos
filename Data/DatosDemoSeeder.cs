using Microsoft.EntityFrameworkCore;
using TiendaMVC.Models;

namespace TiendaMVC.Data;

// Carga productos y clientes de prueba si la base está vacía.
// Así la app funciona igual en cualquier compu o en Render sin correr scripts.
public static class DatosDemoSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<TiendaContext>();

        // Productos de prueba (solo si no hay ninguno).
        if (!await context.Productos.AnyAsync())
        {
            context.Productos.AddRange(
                Producto("Fertilizante cafetalero 18-5-15", "FE-1850", 1, "Saco de 46 kg", 27900, 1, 6, 40, "A-3"),
                Producto("Abono orgánico de broza", "AB-0210", 1, "Saco de 40 kg", 6800, 1, 58, 20, "A-5"),
                Producto("Cal dolomita", "CA-0046", 1, "Saco de 46 kg", 5900, 1, 120, 40, "A-6"),
                Producto("Fungicida para roya", "FU-3301", 2, "Botella de 1 L", 18500, 1, 9, 15, "B-2"),
                Producto("Fungicida cúprico", "FU-3302", 2, "Bolsa de 1 kg", 14200, 1, 22, 10, "B-2"),
                Producto("Fungicida sistémico", "FU-3303", 2, "Botella de 1 L", 21800, 1, 14, 8, "B-2"),
                Producto("Cajuela de madera", "CJ-0001", 3, "Por unidad", 3200, 13, 44, 30, "D-2"),
                Producto("Canasto de recolección", "CN-0002", 3, "Con faja", 4500, 13, 36, 20, "D-2"),
                Producto("Bomba de espalda 20 L", "HE-2020", 4, "Por unidad", 38900, 13, 11, 5, "D-3"),
                Producto("Serrucho y tijera de poda", "HE-1104", 4, "Juego", 12900, 13, 0, 6, "D-1"),
                Producto("Concentrado para ganado", "AN-0701", 5, "Saco de 40 kg", 17500, 1, 25, 10, "C-1"),
                Producto("Desparasitante bovino", "VE-0410", 6, "Frasco de 500 ml", 9800, 1, 18, 8, "C-3")
            );
        }

        // Clientes de prueba (solo si no hay ninguno).
        if (!await context.Clientes.AnyAsync())
        {
            context.Clientes.AddRange(
                Cliente("Finca El Llano", "3-101-778412", "Dota", "Santa María de Dota", "8834-2210", "don Álvaro Mora", 500000, 30, 1),
                Cliente("Finca Las Nubes", "3-101-552310", "Tarrazú", "San Lorenzo de Tarrazú", "8811-4502", null, 500000, 30, 1),
                Cliente("Hacienda Copey", "3-101-410077", "Dota", "Copey de Dota", "8723-9014", null, 800000, 30, 2),
                Cliente("Rodrigo Ureña Solís", "1-0932-0418", "León Cortés", "San Pablo de León Cortés", "8650-1177", null, 0, 0, null),
                Cliente("Microbeneficio La Cumbre", "3-102-668901", "Tarrazú", "San Marcos de Tarrazú", "8902-3345", null, 300000, 15, null),
                Cliente("Cooperativa El Alto", "3-004-231145", "León Cortés", "Santa Cruz de León Cortés", "2546-7788", null, 1000000, 30, 2),
                Cliente("Marta Navarro Blanco", "1-1103-0567", "Tarrazú", "San Lorenzo de Tarrazú", "8477-5521", null, 0, 0, null),
                Cliente("Finca La Esperanza", "3-101-330981", "Dota", "Santa María de Dota", "8590-6620", null, 250000, 30, 1),
                Cliente("Beneficio San Cayetano", "3-101-447320", "Tarrazú", "San Carlos de Tarrazú", "8345-1290", null, 600000, 30, null),
                Cliente("Jorge Fallas Mora", "1-0745-0391", "León Cortés", "San Andrés de León Cortés", "8266-0043", null, 0, 0, null)
            );
        }

        await context.SaveChangesAsync();
    }

    private static Producto Producto(
        string nombre, string codigo, int categoriaId, string unidad,
        decimal precio, decimal impuesto, int stock, int stockMinimo, string ubicacion)
    {
        return new Producto
        {
            Nombre = nombre,
            Codigo = codigo,
            Categoria_Id = categoriaId,
            Unidad = unidad,
            Precio = precio,
            Impuesto = impuesto,
            Stock = stock,
            Stock_Minimo = stockMinimo,
            Ubicacion = ubicacion,
            Estado_Id = 1
        };
    }

    private static Cliente Cliente(
        string nombre, string cedula, string zona, string direccion, string telefono,
        string? contacto, decimal limiteCredito, int diasCredito, int? descuentoId)
    {
        return new Cliente
        {
            Nombre = nombre,
            Cedula = cedula,
            Zona = zona,
            Direccion = direccion,
            Telefono = telefono,
            Contacto = contacto,
            Limite_Credito = limiteCredito,
            Dias_Credito = diasCredito,
            Descuento_Id = descuentoId,
            Estado_Id = 1
        };
    }
}
