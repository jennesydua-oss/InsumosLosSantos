
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaMVC.Data;
using TiendaMVC.Models;
using TiendaMVC.ViewModels;

namespace TiendaMVC.Controllers;

// El Centro de control solo lo ven usuarios con sesión iniciada.
// Las páginas de error (404 y 500) quedan públicas con [AllowAnonymous].
[Authorize(Roles = "Administrador,Ventas,Operaciones")]
public class HomeController : Controller
{
    private readonly TiendaContext _context;

    public HomeController(TiendaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeDashboardViewModel
        {
            ProductosActivos = await _context.Productos.CountAsync(p => p.Estado_Id == 1),

            BajoMinimo = await _context.Productos.CountAsync(p =>
                p.Estado_Id == 1 &&
                p.Stock > 0 &&
                p.Stock <= p.Stock_Minimo),

            Agotados = await _context.Productos.CountAsync(p =>
                p.Estado_Id == 1 &&
                p.Stock == 0),

            ClientesActivos = await _context.Clientes.CountAsync(c =>
                c.Estado_Id == 1),

            PedidosRegistrados = await _context.Pedidos.CountAsync()
        };

        return View(model);
    }

    [AllowAnonymous]
    public IActionResult NoEncontrado()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
