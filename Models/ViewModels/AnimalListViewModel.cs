using System.Collections.Generic;

namespace ProyectoAnimales.Models.ViewModels
{
    public class AnimalListViewModel
    {
        public List<AnimalListCardDTO> Animales { get; set; }
        public List<AnimalListCardDTO> AdoptadosConTexto { get; set; }
        public List<TipoAnimalDTO> TiposAnimal { get; set; }
        public List<TamanoDTO> Tamanos { get; set; }
        public List<SexoDTO> Sexos { get; set; }
        public List<ProvinciaDTO> Provincias { get; set; }
        public List<EstadoSaludDTO> EstadosSalud { get; set; }

        public int? IdTipoAnimalSeleccionado { get; set; }
        public int? IdTamanoSeleccionado { get; set; }
        public int? IdSexoSeleccionado { get; set; }
        public int? IdProvinciaSeleccionada { get; set; }
        public int? IdEstadoSaludSeleccionado { get; set; }
        public string RangoEdadSeleccionado { get; set; }

        public int TotalResultados { get; set; }
        public int PaginaActual { get; set; }
        public int TotalPaginas { get; set; }
        public bool HayMasPaginas => PaginaActual < TotalPaginas;
    }

    public class TipoAnimalDTO
    {
        public int IdTipoAnimal { get; set; }
        public string TipoAnimal { get; set; }
    }

    public class TamanoDTO
    {
        public int IdTamano { get; set; }
        public string Tamano { get; set; }
    }

    public class SexoDTO
    {
        public int IdSexo { get; set; }
        public string Sexo { get; set; }
    }

    public class EstadoSaludDTO
    {
        public int IdEstadoSalud { get; set; }
        public string EstadoSalud { get; set; }
    }
}
