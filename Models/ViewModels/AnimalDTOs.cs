namespace ProyectoAnimales.Models.ViewModels
{
    public class AnimalListCardDTO
    {
        public int IdAnimal { get; set; }
        public string Nombre { get; set; }
        public int? Edad { get; set; }
        public byte[] Imagen { get; set; }
        public bool? Adoptado { get; set; }
        public string TextoAdoptado { get; set; } 
        public int? IdSexo { get; set; } 
    }

    public class AnimalCardDTO
    {
        public int IdAnimal { get; set; }
        public string Nombre { get; set; }
        public int? Edad { get; set; }
        public byte[] Imagen { get; set; }
        public bool? Adoptado { get; set; }
        public int? IdSexo { get; set; } 
    }

    public class AnimalDetalleDTO
    {
        public int IdAnimal { get; set; }
        public string Nombre { get; set; }
        public byte[] Imagen { get; set; }
        public string OtraInfo { get; set; }
        public int? Edad { get; set; }
        public string TipoAnimal { get; set; }
        public string Sexo { get; set; }
        public string Tamano { get; set; }
        public string EstadoSalud { get; set; }
        public bool? AptitudNinos { get; set; }
        public bool? AptitudOtrosAnimales { get; set; }
        public bool? Adoptado { get; set; }
        public string ChipIdentificacion { get; set; }
        public string TextoAdoptado { get; set; }
    }

    public class ProtectoraInfoDTO
    {
        public int IdProtectora { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string CodigoPostal { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string NombreProvincia { get; set; }
        public string LinkWeb { get; set; }
    }
}