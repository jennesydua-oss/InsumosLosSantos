# AgroSantos (TiendaMVC) - Hito 1 (SC-601 Programacion Avanzada)

Aplicacion ASP.NET Core MVC (.NET 10) con Entity Framework Core y SQL Server.
(`Data`, `Models`, `ViewModels`, `Controllers`, `Views`, `Database`).

## Contenido del Hito 1

| Entregable | Donde esta |
|---|---|
| Diagrama ER + justificacion de normalizacion | Documento Word del diagrama (aparte) |
| Solucion MVC base + Migrations iniciales | Todo el proyecto; la carpeta `Migrations` se genera con `Add-Migration` (ver abajo) |
| CRUD de Productos y Clientes (validaciones, filtros, paginacion) | `Controllers/ProductosController.cs`, `Controllers/ClientesController.cs`, `Views/Productos`, `Views/Clientes` |
| Prototipo de vistas (layout/partials) | `Views/Shared/_Layout.cshtml`, `_Alerts`, `_Paginacion`, `_ValidationScriptsPartial` y `_Form` de cada modulo |
| Story map con criterios de aceptacion | `Documentacion/Hito1_StoryMap.docx` (incluye un anexo con la justificacion de normalizacion ampliada) |

## Como ejecutarlo (Visual Studio)

La cadena de conexion de `appsettings.json` usa `Server=localhost` (instancia por defecto de SQL Server).
Si su SQL Server tiene otro nombre (por ejemplo `localhost\SQLEXPRESS`), cambie `Server=` por el nombre
que aparece en SSMS al conectarse (en JSON la barra va doble: `localhost\\SQLEXPRESS`).

1. Clonar el repositorio y abrir `TiendaMVC.slnx`.
2. Abrir **Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes** y ejecutar:

   ```
   Update-Database
   ```

   Esto aplica la migracion `InitialCreate` (carpeta `Migrations`) y crea la base `TiendaMVC_DB` con las
   tablas del ER (Estado, Categorias, Productos, Descuento, Cliente, Rol, Usuarios, UsuarioRol, Pedido,
   Detalle_Pedido y las tablas de Identity), y carga los catalogos (Estados, Roles, Categorias y Descuentos).
   **No ejecutar `Add-Migration InitialCreate`**: la migracion ya existe.
3. (Opcional) Abrir SSMS, conectarse a su servidor y ejecutar
   `Database/01_Datos_Demo.sql` para tener productos y clientes de prueba.
4. Presionar **F5**. Al arrancar se crean los usuarios de prueba.

### Usuarios de prueba

| Usuario | Contrasena | Rol |
|---|---|---|
| admin@demo.local | Passw0rd! | Administrador |
| ventas@demo.local | Passw0rd! | Ventas |
| ops@demo.local | Passw0rd! | Operaciones |

### Si sale "Unable to connect" / error de conexion

- Revisar que el servicio de SQL Server este en ejecucion (`services.msc` > SQL Server).
- Revisar que el `Server=` de `appsettings.json` sea el mismo nombre de servidor que usa en SSMS.

