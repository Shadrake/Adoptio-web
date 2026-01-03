using System;
using System.ComponentModel.DataAnnotations;

namespace ProyectoAnimales.Models.ViewModels
{
    public class DonacionViewmodel
    {
        [Required(ErrorMessage = "Debes donar un minimo de 0.01 de tu divisa")]
        public decimal CantidadDinero { get; set; }
        public bool Anonima { get; set; }

        public bool Fecha { get; set; }

    }
}
