using Microsoft.AspNetCore.Mvc;
using TiendaMVC.Models;

namespace TiendaMVC.Helpers;

public static class FotoProducto
{
    // Dirección de la foto para usar en <img src="...">.
    // Si la foto está guardada en la base, se pide a Productos/Foto/{id}.
    public static string? UrlFoto(this IUrlHelper url, Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Imagen))
        {
            return null;
        }

        if (producto.Imagen.StartsWith("data:"))
        {
            // "v" cambia cuando cambia la foto, así el navegador no muestra la vieja.
            return url.Action("Foto", "Productos", new { id = producto.Producto_Id, v = producto.Imagen.Length });
        }

        return producto.Imagen;
    }
}
