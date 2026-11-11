
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;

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
});

var app = builder.Build();
// Crear los usuarios y asignar sus roles.
await IdentitySeeder.SeedAsync(app.Services);

// Configuración de errores.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Página personalizada para errores 404.
app.UseStatusCodePagesWithReExecute("/Home/NoEncontrado");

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
