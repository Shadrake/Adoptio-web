using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

public class ProtectoraRegisterViewModel
{
    [Required(ErrorMessage = "El nombre de la protectora es obligatorio")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El nombre del presidente/a es obligatorio")]
    public string NombrePresident { get; set; }

    public IFormFile LogoImagen { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [Phone(ErrorMessage = "Formato de teléfono inválido")]
    public string Telefono { get; set; }

    [Required(ErrorMessage = "El correo electrónico es obligatorio")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido")]
    public string Email { get; set; }

    public string Direccion { get; set; }

    [Required(ErrorMessage = "La comunidad autónoma es obligatoria")]
    public int? IdCcaa { get; set; }

    [Required(ErrorMessage = "La provincia es obligatoria")]
    public int? IdProvincia { get; set; }

    [Required(ErrorMessage = "El código postal es obligatorio")]
    public string CodigoPostal { get; set; }

    [Required(ErrorMessage = "El NIF es obligatorio")]
    public string Nif { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
    public string Contrasena { get; set; }

    [Required(ErrorMessage = "Debe repetir la contraseña")]
    [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden")]
    public string RepitaContrasena { get; set; }
}
