using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProyectoAnimales.Models.ViewModels;
using System.Linq;
using System.Collections.Generic;

namespace ProyectoAnimales.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));

            var tipos = dal.ObtenerTiposAnimal()
                           .Select(t => new TipoAnimalDTO { IdTipoAnimal = t.IdTipoAnimal, TipoAnimal = t.TipoAnimal })
                           .ToList();

            var tamanos = dal.ObtenerTamanos()
                             .Select(t => new TamanoDTO { IdTamano = t.IdTamano, Tamano = t.Tamano })
                             .ToList();

            var sexos = dal.ObtenerSexos()
                           .Select(s => new SexoDTO { IdSexo = s.IdSexo, Sexo = s.Sexo })
                           .ToList();

            var provincias = dal.ObtenerProvincias()
                                .Select(p => new ProvinciaDTO { IdProvincia = p.IdProvincia, NombreProvincia = p.NombreProvincia })
                                .ToList();

            var urgentes = dal.ObtenerAnimalesUrgentes(); 
            var urgentesDTO = urgentes.Select(a => new AnimalListCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue ? CalcularEdad(a.FechaNacimiento.Value) : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado
            }).ToList();

            var adoptados = dal.ObtenerAnimalesAdoptadosConTexto();
            var adoptadosDTO = adoptados.Select(a => new AnimalListCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue ? CalcularEdad(a.FechaNacimiento.Value) : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado,
                TextoAdoptado = a.TextoAdoptado
            }).ToList();

            var vm = new AnimalListViewModel
            {
                Animales = urgentesDTO,
                AdoptadosConTexto = adoptadosDTO, 
                TiposAnimal = tipos,
                Tamanos = tamanos,
                Sexos = sexos,
                Provincias = provincias,
                IdTipoAnimalSeleccionado = null,
                IdTamanoSeleccionado = null,
                IdSexoSeleccionado = null,
                IdProvinciaSeleccionada = null,
                RangoEdadSeleccionado = null,
                TotalResultados = urgentesDTO.Count
            };

            return View(vm);
        }

        public IActionResult SobreNosotros()
        {
            return View();
        }

        public IActionResult Contacto()
        {
            return View();
        }

        private int CalcularEdad(DateOnly fechaNacimiento)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Now);
            int edad = hoy.Year - fechaNacimiento.Year;

            if (hoy.Month < fechaNacimiento.Month ||
                (hoy.Month == fechaNacimiento.Month && hoy.Day < fechaNacimiento.Day))
            {
                edad--;
            }

            return edad;
        }
    }
}
