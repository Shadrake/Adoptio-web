using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ProyectoAnimales.Models.ViewModels
{
    public class EditarAnimalViewModel
    {
        public int? IdAnimal { get; set; }
        public int IdProtectora { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        public int? FkidTipoAnimal { get; set; }
        public int? FkidSexo { get; set; }
        public int? FkidTamano { get; set; }
        public int? FkidEstadoSaludAnimal { get; set; }

        public string ChipIdentificacion { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public DateOnly? FechaLlegadaAprotectora { get; set; }

        public bool? Adoptado { get; set; }
        public string OtraInfo { get; set; }
        public bool? AptitudNinos { get; set; }
        public bool? AptitudOtrosAnimales { get; set; }

        public IFormFile ImagenFile { get; set; }
        public byte[] ImagenActual { get; set; }

        public List<TipoAnimalDTO> TiposAnimal { get; set; }
        public List<TamanoDTO> Tamanos { get; set; }
        public List<SexoDTO> Sexos { get; set; }
        public List<EstadoSaludDTO> EstadosSalud { get; set; }
        public string TextoAdoptado { get; set; }
    }

 
}

