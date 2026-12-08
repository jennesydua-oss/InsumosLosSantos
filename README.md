# AgroSantos (Insumos Los Santos) - TiendaMVC

Aplicación web ASP.NET Core MVC (.NET 10) con Entity Framework Core 10, base de datos PostgreSQL alojada en **Supabase** y despliegue en la nube mediante Docker en **Render**.

---

## 🚀 Arquitectura y Tecnologías

* **Framework:** ASP.NET Core MVC (.NET 10)
* **ORM:** Entity Framework Core 10
* **Proveedor de Base de Datos:** Npgsql (`Npgsql.EntityFrameworkCore.PostgreSQL`)
* **Base de Datos en la Nube:** Supabase PostgreSQL (Session Pooler)
* **Autenticación y Autorización:** ASP.NET Core Identity con roles (`Administrador`, `Ventas`, `Operaciones`) y cookies seguras sobre HTTPS
* **Contenedores y Despliegue:** Docker multi-etapa en Render Web Services
* **Frontend:** Razor Views, Bootstrap 5, JavaScript interactivo para cálculo en vivo de pedidos y gestión de inventario

---

## 📦 Estructura del Proyecto

* **`Controllers/`**: Controladores MVC (`Productos`, `Clientes`, `Pedidos`, `Inventario`, `Account`, `Home`) y APIs REST (`ProductosApi`, `PedidosApi`).
* **`Data/`**: `TiendaContext` (mapeo relacional y catálogos) e `IdentitySeeder` (inicialización de usuarios y roles).
* **`Models/`**: Entidades del modelo de dominio (`Producto`, `Cliente`, `Pedido`, `DetallePedido`, `MovimientoInventario`, `Usuario`, `Rol`, etc.).
* **`ViewModels/`**: Modelos de vista para formularios, listados paginados y DTOs de cálculo.
* **`Services/`**: Reglas de negocio desacopladas (`CalculadoraPedidos`).
* **`Views/`**: Vistas Razor con diseño responsive y componentes parciales reutilizables.
* **`Migrations/`**: 
  * `Migrations/PostgreSql/`: Migraciones activas de Entity Framework Core para PostgreSQL.
  * `Migrations/` (raíz): Migraciones históricas de SQL Server preservadas como referencia de auditoría.

---

## ⚙️ Configuración y Ejecución Local

### 1. Requisitos Previos
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Acceso al proyecto de Supabase PostgreSQL (o una instancia local de PostgreSQL)

### 2. Configurar la Cadena de Conexión de forma Segura (.NET User Secrets)
Para no exponer credenciales en el control de versiones, configure la cadena de conexión mediante **User Secrets**:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=aws-0-[region].pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.[project-ref];Password=[TU_CONTRASENA];SSL Mode=Require;Trust Server Certificate=true;"
```

*Alternativamente, puede definir la variable de entorno `ConnectionStrings__DefaultConnection` o `DATABASE_URL`.*

### 3. Ejecutar la Aplicación
```powershell
dotnet restore
dotnet build
dotnet run
```
La aplicación inicializará automáticamente los catálogos y usuarios de prueba si no existen en la base de datos.

---

## 👥 Usuarios y Roles de Demostración

| Usuario | Contraseña | Rol Asignado |
|---|---|---|
| `admin@demo.local` | `Passw0rd!` | **Administrador** (Acceso total) |
| `ventas@demo.local` | `Passw0rd!` | **Ventas** (Catálogo, clientes y toma de pedidos) |
| `ops@demo.local` | `Passw0rd!` | **Operaciones** (Gestión de inventario y pedidos) |

---

## 🔌 API y Servicios de Apoyo (AJAX)

Endpoints accesibles para usuarios autenticados:

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/productos/buscar?q={texto}` | Búsqueda rápida de productos activos para autocompletado. |
| `POST` | `/api/pedidos/calcular` | Cálculo de subtotales, descuentos e impuestos en tiempo real con validación del lado del servidor. |

---

## 🐳 Despliegue en Render (Docker)

El proyecto incluye un `Dockerfile` multi-etapa optimizado para .NET 10:

1. **Crear un nuevo Web Service en Render** conectado al repositorio de GitHub.
2. **Entorno de ejecución:** Docker.
3. **Variables de Entorno en Render:**
   * `ConnectionStrings__DefaultConnection`: Cadena de conexión al Session Pooler de Supabase.
   * `ASPNETCORE_ENVIRONMENT`: `Production`
   * `ASPNETCORE_URLS`: `http://+:10000`
4. El servicio escucha de forma predeterminada en el puerto `10000` y procesa encabezados `X-Forwarded-*` para terminación SSL transparente.
