
using System.ComponentModel.DataAnnotations;

namespace TiendaMVC.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Escribí tu correo para continuar.")]
    [EmailAddress(ErrorMessage = "Ese correo no tiene un formato válido, por ejemplo nombre@agrosantos.cr.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribí tu contraseña para continuar.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
