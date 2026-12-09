
using System.Globalization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Soporte seguro para proxy inverso de Render (HTTPS / X-Forwarded-*).
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
    options.ForwardLimit = 1;
});

// Cultura fija (punto decimal).
var cultura = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

builder.Services.AddControllersWithViews();

// Compatibilidad de DateTime con PostgreSQL (Npgsql).
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Conexión a PostgreSQL (Supabase / Render).
// Lee desde ConnectionStrings:DefaultConnection o la variable de entorno DATABASE_URL / ConnectionStrings__DefaultConnection.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["DATABASE_URL"];

builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseNpgsql(connectionString)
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
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    // En la API se responde 401 o 403 en vez de redirigir al login.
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

// Servicio para calcular los totales del pedido.
builder.Services.AddScoped<ICalculadoraPedidos, CalculadoraPedidos>();

var app = builder.Build();

// Aplicar encabezados reenviados antes de cualquier otro middleware.
app.UseForwardedHeaders();

// Crear los usuarios y asignar sus roles si no existen.
await IdentitySeeder.SeedAsync(app.Services);

// Cargar productos y clientes de prueba si la base está vacía.
await DatosDemoSeeder.SeedAsync(app.Services);

// Configuración de errores (página 500).
app.UseExceptionHandler("/Home/Error");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Página para errores 404 y otros códigos (no aplica a la API).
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
