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

## API (Hito 2)

Endpoints de apoyo para AJAX. **Solo usuarios autenticados**: sin sesion responden `401`.

| Metodo | Ruta | Que hace |
|---|---|---|
| GET | `/api/productos/buscar?q=texto` | Hasta 10 productos activos cuyo nombre o codigo contiene el texto: `{ id, codigo, nombre, unidad, precio, impuesto, stock }` |
| POST | `/api/pedidos/calcular` | Recibe `[{ productoId, cantidad, descuentoId }]` y responde `{ subtotal, impuestos, total, lineas }` |

- El descuento se envia como `descuentoId` (catalogo de descuentos) y el servidor usa siempre los precios,
  impuestos y porcentajes **de la base de datos**, nunca los que manda el navegador.
- La regla de calculo vive en `Services/CalculadoraPedidos.cs` y la usan tanto la API como
  `PedidosController` al guardar, asi el total que se ve en pantalla es el mismo que se guarda
  (principio de responsabilidad unica).
- La pantalla **Pedidos > Nuevo** (`wwwroot/js/pedidos-create.js`) usa las dos rutas: autosuggest al escribir
  y recalculo de totales en vivo al cambiar cantidades o descuentos.

## Inventario y bitacora de movimientos (Hito 2)

Menu **Inventario** (solo **Administrador** y **Operaciones**; Ventas recibe "Acceso denegado").

- Lista de existencias con filtros (todos, bajo el minimo, agotados), busqueda y paginacion.
- **Registrar movimiento**: *Entrada* (compra a proveedor, devolucion) suma stock; *Salida* (dano, vencimiento,
  perdida) resta stock. El inventario **nunca puede quedar negativo** (se valida en el servidor y la tabla
  tiene un `CHECK`).
- Cada cambio queda en la tabla **`Movimiento_Inventario`** (bitacora): producto, tipo, cantidad,
  stock antes y despues, nota, usuario y fecha.
- Al **confirmar un pedido** se registra automaticamente una salida tipo *Venta* por cada producto,
  ligada al pedido (`Pedido_Id`).

La tabla se crea con la migracion `AgregarMovimientosInventario`. Si ya tenia la base creada,
solo ejecute de nuevo `Update-Database`.

## Manejo de errores y logging (Hito 2)

- **404**: vista personalizada `Views/Home/NoEncontrado.cshtml` para rutas que no existen o registros que no
  se encuentran (`NotFound()`). Configurado con `UseStatusCodePagesWithReExecute("/Home/Estado/{0}")`.
- **500**: vista personalizada `Views/Shared/Error.cshtml` con `UseExceptionHandler("/Home/Error")`.
  Se usa tambien en Development para poder mostrarla en la demo. El usuario solo ve un mensaje amable
  y un codigo de referencia; el detalle tecnico (excepcion y stack trace) queda en el log.
- **API**: no usa esas paginas; responde sus codigos tal cual (`401`, `404`) y, ante un error, JSON (ProblemDetails).
- **Demo del 500**: con sesion de **Administrador** abrir `/Home/ProbarError` (lanza un error a proposito).
- **Logging** con `ILogger` (ventana *Salida* de Visual Studio o consola): inicios de sesion (exitosos, fallidos
  y de usuarios desactivados), altas, cambios y archivado de productos y clientes, cambios de precio,
  pedidos registrados, movimientos de inventario, 404 y errores no controlados con su referencia.

### Usuarios de prueba

| Usuario | Contrasena | Rol |
|---|---|---|
| admin@demo.local | Passw0rd! | Administrador |
| ventas@demo.local | Passw0rd! | Ventas |
| ops@demo.local | Passw0rd! | Operaciones |

### Si sale "Unable to connect" / error de conexion

- Revisar que el servicio de SQL Server este en ejecucion (`services.msc` > SQL Server).
- Revisar que el `Server=` de `appsettings.json` sea el mismo nombre de servidor que usa en SSMS.

