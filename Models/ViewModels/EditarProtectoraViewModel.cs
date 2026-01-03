using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProyectoAnimales.Models.ViewModels
{
    public class EditarProtectoraViewModel
    {
        public int IdProtectora { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        public string Direccion { get; set; }
        public string CodigoPostal { get; set; }

        [Required(ErrorMessage = "El NIF es obligatorio")]
        public string Nif { get; set; }

        [Required(ErrorMessage = "El nombre del presidente es obligatorio")]
        public string NombrePresident { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }

        public string Descripcion { get; set; }
        public string LinkWeb { get; set; }
        public string LinkContacto { get; set; }
        public string NumeroBancario { get; set; }

        public int? FKIdProvincia { get; set; }

        public IFormFile ImagenFile { get; set; }
        public byte[] ImagenActual { get; set; }

        public string NuevaContrasena { get; set; }
        public string ConfirmarContrasena { get; set; }
    }
}

