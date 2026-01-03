using System.Collections.Generic;

namespace ProyectoAnimales.Models.ViewModels
{
    public class DetallesMascotaViewModel
    {
        public AnimalDetalleDTO Animal { get; set; }
        public ProtectoraInfoDTO Protectora { get; set; }
        public List<AnimalListCardDTO> OtrosAnimales { get; set; }
        public List<string> FotosAdicionales { get; set; }
    }
}

