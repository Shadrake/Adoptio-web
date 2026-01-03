using System.Collections.Generic;

namespace ProyectoAnimales.Models.ViewModels
{
    public class ProtectoraListViewModel
    {
        public List<Protectora> Protectoras { get; set; }
        public List<ProvinciaDTO> Provincias { get; set; }
        public int? IdProvinciaSeleccionada { get; set; }
    }

    public class ProvinciaDTO
    {
        public int IdProvincia { get; set; }
        public string NombreProvincia { get; set; }
    }
}