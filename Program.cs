
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Cultura fija (punto decimal).
var cultura = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

builder.Services.AddControllersWithViews();

// Conexión a SQL Server.
builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
// Configuración de ASP.NET Core Identity.
builder.Services.AddIdentity<Usuario, Rol>(options =>
{
    // Configuración de contraseñas.
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Configuración de usuarios.
    options.User.RequireUniqueEmail = true;

    // Configuración de inicio de sesión.
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<TiendaContext>()
.AddDefaultTokenProviders();

// Configuración de las cookies de autenticación.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.Cookie.Name = "AgroSantos.Identity";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    // Para la API (/api/...) no se redirige al login: se responde 401 o 403,
    // que es lo que espera una llamada AJAX.
    options.Events.OnRedirectToLogin = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        contexto.Response.Redirect(contexto.RedirectUri);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        contexto.Response.Redirect(contexto.RedirectUri);
        return Task.CompletedTask;
    };
});

// Servicio con la regla de cálculo de totales (lo usan la API y PedidosController).
builder.Services.AddScoped<ICalculadoraPedidos, CalculadoraPedidos>();

var app = builder.Build();
// Crear los usuarios y asignar sus roles.
await IdentitySeeder.SeedAsync(app.Services);

// ---------- Manejo de errores ----------
// Errores no controlados (500): se registran en el log y se muestra la vista
// personalizada Views/Shared/Error.cshtml. Se usa también en Development para
// que la vista se vea en la demo; el detalle técnico queda en el log
// (ventana de salida / consola de Visual Studio), nunca en pantalla.
app.UseExceptionHandler("/Home/Error");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Códigos de estado sin contenido (404, 400, 405...): vista personalizada.
// No se aplica a la API (/api/...), que responde sus códigos tal cual (ej. 401).
app.UseWhen(
    contexto => !contexto.Request.Path.StartsWithSegments("/api"),
    rama => rama.UseStatusCodePagesWithReExecute("/Home/Estado/{0}"));

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
