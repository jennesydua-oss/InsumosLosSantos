
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TiendaMVC.Models;

namespace TiendaMVC.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<Usuario> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<Usuario> signInManager,
        ILogger<AccountController> logger)
    {
        _signInManager = signInManager;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        // Un usuario archivado (Estado_Id distinto de 1) no puede iniciar sesión.
        var usuario = await _signInManager.UserManager.FindByEmailAsync(model.Email);

        if (usuario != null && usuario.Estado_Id != 1)
        {
            _logger.LogWarning("Intento de ingreso de un usuario desactivado: {Email}.", model.Email);

            ModelState.AddModelError(
                string.Empty,
                "Este usuario está desactivado. Pedile ayuda a la administración.");

            return View(model);
        }

        var resultado = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (resultado.Succeeded)
        {
            _logger.LogInformation("Inicio de sesión: {Email}.", model.Email);

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        // No se registra la contraseña, solo el correo que se intentó.
        _logger.LogWarning("Inicio de sesión fallido para {Email}.", model.Email);

        ModelState.AddModelError(
            string.Empty,
            "El correo o la contraseña no coinciden. Revisalos e intentá de nuevo.");

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        _logger.LogInformation("Cierre de sesión: {Email}.", User.Identity?.Name);

        await _signInManager.SignOutAsync();

        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
