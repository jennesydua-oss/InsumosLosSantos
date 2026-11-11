
using Microsoft.AspNetCore.Identity;
using TiendaMVC.Models;

namespace TiendaMVC.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<Usuario>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<Rol>>();

        // Usuarios de demostración.
        var usuarios = new[]
        {
            new
            {
                Nombre = "Administrador",
                Email = "admin@demo.local",
                Rol = "Administrador"
            },
            new
            {
                Nombre = "Ventas",
                Email = "ventas@demo.local",
                Rol = "Ventas"
            },
            new
            {
                Nombre = "Operaciones",
                Email = "ops@demo.local",
                Rol = "Operaciones"
            }
        };

        foreach (var datos in usuarios)
        {
            // Verificar que el rol exista.
            if (!await roleManager.RoleExistsAsync(datos.Rol))
            {
                throw new InvalidOperationException(
                    $"El rol {datos.Rol} no existe en la base de datos.");
            }

            // Buscar si el usuario ya existe.
            var usuario = await userManager.FindByEmailAsync(datos.Email);

            // Crear el usuario si todavía no existe.
            if (usuario == null)
            {
                usuario = new Usuario
                {
                    Nombre = datos.Nombre,
                    UserName = datos.Email,
                    Email = datos.Email,
                    Estado_Id = 1,
                    EmailConfirmed = true
                };

                var resultado = await userManager.CreateAsync(
                    usuario,
                    "Passw0rd!"
                );

                if (!resultado.Succeeded)
                {
                    var errores = string.Join(
                        "; ",
                        resultado.Errors.Select(e => e.Description)
                    );

                    throw new InvalidOperationException(
                        $"No se pudo crear {datos.Email}: {errores}");
                }
            }

            // Asignar el rol si todavía no lo tiene.
            if (!await userManager.IsInRoleAsync(usuario, datos.Rol))
            {
                var resultado = await userManager.AddToRoleAsync(
                    usuario,
                    datos.Rol
                );

                if (!resultado.Succeeded)
                {
                    var errores = string.Join(
                        "; ",
                        resultado.Errors.Select(e => e.Description)
                    );

                    throw new InvalidOperationException(
                        $"No se pudo asignar el rol {datos.Rol}: {errores}");
                }
            }
        }
    }
}
