using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TiendaMVC.Models;

// Mismo patron del profesor: las validaciones viven en clases "Metadata" aparte
// y se enlazan con [ModelMetadataType], asi el modelo principal queda limpio.

[ModelMetadataType(typeof(ProductoMetadata))]
public partial class Producto
{
}

[ModelMetadataType(typeof(ClienteMetadata))]
public partial class Cliente
{
}

public class ProductoMetadata
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede pasar de 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(30, ErrorMessage = "El código no puede pasar de 30 caracteres.")]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
    [Display(Name = "Categoría")]
    public int Categoria_Id { get; set; }

    [Required(ErrorMessage = "La presentación es obligatoria.")]
    [StringLength(50, ErrorMessage = "La presentación no puede pasar de 50 caracteres.")]
    [Display(Name = "Presentación")]
    public string Unidad { get; set; } = string.Empty;

    [Range(0.01, 99999999, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Precio { get; set; }

    [Range(0, 100, ErrorMessage = "El impuesto debe estar entre 0 y 100.")]
    [Display(Name = "Impuesto")]
    public decimal Impuesto { get; set; }

    [Range(0, 1000000, ErrorMessage = "Las existencias deben ser 0 o más.")]
    [Display(Name = "Existencias")]
    public int Stock { get; set; }

    [Range(0, 1000000, ErrorMessage = "El mínimo debe ser 0 o más.")]
    [Display(Name = "Mínimo")]
    public int Stock_Minimo { get; set; }

    [StringLength(10, ErrorMessage = "El estante no puede pasar de 10 caracteres.")]
    [Display(Name = "Estante")]
    public string? Ubicacion { get; set; }

    [StringLength(250)]
    [Display(Name = "Foto")]
    public string? Imagen { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado.")]
    [Display(Name = "Estado")]
    public int Estado_Id { get; set; }
}

public class ClienteMetadata
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede pasar de 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [StringLength(20, ErrorMessage = "La cédula no puede pasar de 20 caracteres.")]
    [RegularExpression(@"^[0-9\-]+$", ErrorMessage = "La cédula solo puede tener números y guiones.")]
    [Display(Name = "Cédula")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione la zona.")]
    public string Zona { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "La dirección no puede pasar de 200 caracteres.")]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^[0-9+\-\s]{8,20}$", ErrorMessage = "El teléfono debe tener entre 8 y 20 dígitos.")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "El contacto no puede pasar de 100 caracteres.")]
    public string? Contacto { get; set; }

    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(100, ErrorMessage = "El correo no puede pasar de 100 caracteres.")]
    public string? Correo { get; set; }

    [Range(0, 99999999, ErrorMessage = "El límite de crédito debe ser 0 o más.")]
    [Display(Name = "Límite de crédito")]
    public decimal Limite_Credito { get; set; }

    [Range(0, 365, ErrorMessage = "Los días de crédito deben estar entre 0 y 365.")]
    [Display(Name = "Días de crédito")]
    public int Dias_Credito { get; set; }

    [Display(Name = "Descuento")]
    public int? Descuento_Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado.")]
    [Display(Name = "Estado")]
    public int Estado_Id { get; set; }
}
