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

1. Abrir `TiendaMVC.slnx` (o el `.csproj`).
2. Revisar la cadena de conexion en `appsettings.json` (`Server=localhost` por defecto).
3. Abrir **Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes** y ejecutar:

   ```
   Add-Migration InitialCreate
   Update-Database
   ```

   Esto crea la carpeta `Migrations` y la base de datos `TiendaMVC_DB` con las 9 tablas del ER
   (Estado, Categorias, Productos, Descuento, Cliente, Rol, Usuarios, Pedido, Detalle_Pedido)
   y carga los catálogos (Estados, Roles, Categorías y Descuentos).
4. (Opcional) Ejecutar `Database/01_Datos_Demo.sql` en SSMS para tener productos y clientes de prueba.
5. Presionar **F5**.

