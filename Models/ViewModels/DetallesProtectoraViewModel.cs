using System.Collections.Generic;

namespace ProyectoAnimales.Models.ViewModels
{
    public class DetallesProtectoraViewModel
    {
        public Protectora Protectora { get; set; }
        public string NombreProvincia { get; set; } 
        public List<AnimalCardDTO> Animales { get; set; }
        public List<string> FotosAdicionales { get; set; }
    }
}
