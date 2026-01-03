using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using ProyectoAnimales.Models;
using ProyectoAnimales.Models.ViewModels;
using System;
using System.Linq;

namespace ProyectoAnimales.Controllers
{
    public class AnimalController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public AnimalController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        public IActionResult Animales(int? idTipoAnimal, int? idTamano, int? idSexo,
                               string rangoEdad, int? idProvincia, int? idEstadoSalud, int pagina = 1)
        {
            int itemsPorPagina = 6;
            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));

            var animales = (idTipoAnimal.HasValue || idTamano.HasValue || idSexo.HasValue ||
                           idProvincia.HasValue || idEstadoSalud.HasValue || !string.IsNullOrEmpty(rangoEdad))
                ? dal.FiltrarAnimales(idTipoAnimal, idTamano, idSexo, idProvincia, rangoEdad, idEstadoSalud)
                : dal.ObtenerAnimalesDisponibles();

            var tiposAnimalData = dal.ObtenerTiposAnimal();
            var tamanosData = dal.ObtenerTamanos();
            var sexosData = dal.ObtenerSexos();
            var provinciasData = dal.ObtenerProvincias();
            var estadosSaludData = dal.ObtenerEstadosSalud();

            var animalesDTO = animales.Select(a => new AnimalListCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue
                    ? CalcularEdad(a.FechaNacimiento.Value)
                    : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado,
                IdSexo = a.FkidSexo
            }).ToList();

            int totalAnimales = animalesDTO.Count;
            var animalesPaginados = animalesDTO
                .Skip((pagina - 1) * itemsPorPagina)
                .Take(itemsPorPagina)
                .ToList();

            var viewModel = new AnimalListViewModel
            {
                Animales = animalesPaginados,
                TiposAnimal = tiposAnimalData.Select(t => new TipoAnimalDTO
                {
                    IdTipoAnimal = t.IdTipoAnimal,
                    TipoAnimal = t.TipoAnimal
                }).ToList(),
                Tamanos = tamanosData.Select(t => new TamanoDTO
                {
                    IdTamano = t.IdTamano,
                    Tamano = t.Tamano
                }).ToList(),
                Sexos = sexosData.Select(s => new SexoDTO
                {
                    IdSexo = s.IdSexo,
                    Sexo = s.Sexo
                }).ToList(),
                Provincias = provinciasData.Select(p => new ProvinciaDTO
                {
                    IdProvincia = p.IdProvincia,
                    NombreProvincia = p.NombreProvincia
                }).ToList(),
                EstadosSalud = estadosSaludData.Select(e => new EstadoSaludDTO
                {
                    IdEstadoSalud = e.IdEstadoSalud,
                    EstadoSalud = e.EstadoSalud
                }).ToList(),
                IdTipoAnimalSeleccionado = idTipoAnimal,
                IdTamanoSeleccionado = idTamano,
                IdSexoSeleccionado = idSexo,
                IdProvinciaSeleccionada = idProvincia,
                IdEstadoSaludSeleccionado = idEstadoSalud,
                RangoEdadSeleccionado = rangoEdad,
                PaginaActual = pagina,
                TotalResultados = totalAnimales,
                TotalPaginas = (int)Math.Ceiling((double)totalAnimales / itemsPorPagina)
            };

            return View(viewModel);
        }

        public IActionResult ObtenerImagenAnimal(int id)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = "SELECT Imagen FROM Animal WHERE IdAnimal = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                var imagen = cmd.ExecuteScalar() as byte[];

                if (imagen != null)
                {
                    return File(imagen, "image/jpeg");
                }
            }

            return NotFound();
        }

        public IActionResult DetallesMascota(int id)
        {
            var animalDal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));
            var protectoraDal = new ProtectoraDAL(_configuration.GetConnectionString("DefaultConnection"));

            var (animal, tipoAnimal, sexo, tamano, estadoSalud) = animalDal.ObtenerDetallesCompletos(id);

            if (animal == null)
            {
                return NotFound();
            }

            var animalDTO = new AnimalDetalleDTO
            {
                IdAnimal = animal.IdAnimal,
                Nombre = animal.Nombre,
                Imagen = animal.Imagen,
                OtraInfo = animal.OtraInfo,
                Edad = animal.FechaNacimiento.HasValue ? CalcularEdad(animal.FechaNacimiento.Value) : null,
                TipoAnimal = tipoAnimal,
                Sexo = sexo,
                Tamano = tamano,
                EstadoSalud = estadoSalud,
                AptitudNinos = animal.AptitudNinos,
                AptitudOtrosAnimales = animal.AptitudOtrosAnimales,
                Adoptado = animal.Adoptado,
                ChipIdentificacion = animal.ChipIdentificacion,
                TextoAdoptado = animal.TextoAdoptado
            };

            ProtectoraInfoDTO protectoraDTO = null;
            if (animal.FkidProtectora.HasValue)
            {
                var (protectora, nombreProvincia) = protectoraDal.ObtenerProtectoraConProvincia(animal.FkidProtectora.Value);

                if (protectora != null)
                {
                    protectoraDTO = new ProtectoraInfoDTO
                    {
                        IdProtectora = protectora.IdProtectora,
                        Nombre = protectora.Nombre,
                        Direccion = protectora.Direccion,
                        Telefono = protectora.Telefono,
                        Email = protectora.Email,
                        NombreProvincia = nombreProvincia,
                        LinkWeb = protectora.LinkWeb
                    };
                }
            }

            var otrosAnimales = animalDal.ObtenerOtrosAnimalesMismaProtectora(id, animal.FkidProtectora, 8);
            var otrosAnimalesDTO = otrosAnimales.Select(a => new AnimalListCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue ? CalcularEdad(a.FechaNacimiento.Value) : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado,
                TextoAdoptado = a.TextoAdoptado
            }).ToList();

            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));
            var direccion = dal.ObtenerDireccionProtectoraPorAnimal(id);
            var codigoPostal = dal.ObtenerCodigoPostalProtectoraPorAnimal(id);

            var fotosAdicionales = ObtenerFotosAdicionalesAnimal(id);

            var viewModel = new DetallesMascotaViewModel
            {
                Animal = animalDTO,
                Protectora = protectoraDTO,
                OtrosAnimales = otrosAnimalesDTO,
                FotosAdicionales = fotosAdicionales
            };

            viewModel.Protectora.Direccion = direccion;
            viewModel.Protectora.CodigoPostal = codigoPostal;

            return View(viewModel);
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

        private List<string> ObtenerFotosAdicionalesAnimal(int idAnimal)
        {
            List<string> fotos = new List<string>();

            string carpetaFotos = Path.Combine(_environment.WebRootPath, "images", "animales", idAnimal.ToString());

            if (Directory.Exists(carpetaFotos))
            {
                var archivos = Directory.GetFiles(carpetaFotos, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                               f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                               f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(f => f);

                foreach (var archivo in archivos)
                {
                    string nombreArchivo = Path.GetFileName(archivo);
                    fotos.Add($"/images/animales/{idAnimal}/{nombreArchivo}");
                }
            }

            return fotos;
        }
        [HttpGet]
        public IActionResult CargarMasAnimales(int? idTipoAnimal, int? idTamano, int? idSexo,
                               string rangoEdad, int? idProvincia, int pagina = 1)
        {
            int itemsPorPagina = 6;
            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));

            var animales = (idTipoAnimal.HasValue || idTamano.HasValue || idSexo.HasValue ||
                           idProvincia.HasValue || !string.IsNullOrEmpty(rangoEdad))
                ? dal.FiltrarAnimales(idTipoAnimal, idTamano, idSexo, idProvincia, rangoEdad)
                : dal.ObtenerAnimalesDisponibles();

            var animalesDTO = animales.Select(a => new AnimalListCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue
                    ? CalcularEdad(a.FechaNacimiento.Value)
                    : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado,
                IdSexo = a.FkidSexo
            }).ToList();

            var animalesPaginados = animalesDTO
                .Skip((pagina - 1) * itemsPorPagina)
                .Take(itemsPorPagina)
                .ToList();

            return PartialView("_AnimalCards", animalesPaginados);
        }
    }
}

