using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProyectoAnimales.Models.ViewModels
{
    public class EditarUsuarioViewModel
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; }

        public string Direccion { get; set; }
        public string CodigoPostal { get; set; }
        public DateOnly? FechaNacimiento { get; set; }

        public IFormFile ImagenFile { get; set; }
        public byte[] ImagenActual { get; set; }

        public string NuevaContrasena { get; set; }
        public string ConfirmarContrasena { get; set; }
    }
}

