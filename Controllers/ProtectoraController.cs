using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using ProyectoAnimales.Models;
using ProyectoAnimales.Models.ViewModels;
using ProyectoAnimales.Helpers;
using System;
using System.Linq;
using System.IO;
using System.Threading.Tasks;

namespace ProyectoAnimales.Controllers
{
    public class ProtectoraController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public ProtectoraController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        public IActionResult ListaProtectora(int? idProvincia = null)
        {
            var dal = new ProtectoraDAL(_configuration.GetConnectionString("DefaultConnection"));

            var protectoras = idProvincia.HasValue
                ? dal.FiltrarProtectoras(idProvincia)
                : dal.ObtenerTodasProtectoras();

            var provinciasData = dal.ObtenerProvincias();
            var provincias = provinciasData.Select(p => new ProvinciaDTO
            {
                IdProvincia = p.IdProvincia,
                NombreProvincia = p.NombreProvincia
            }).ToList();

            var viewModel = new ProtectoraListViewModel
            {
                Protectoras = protectoras,
                Provincias = provincias,
                IdProvinciaSeleccionada = idProvincia
            };

            return View(viewModel);
        }

        public IActionResult DetallesProtectora(int id)
        {
            var dal = new ProtectoraDAL(_configuration.GetConnectionString("DefaultConnection"));
            var protectora = dal.ObtenerProtectoraPorId(id);

            if (protectora == null)
            {
                return NotFound();
            }

            var animales = dal.ObtenerAnimalesPorProtectora(id);

            var animalesDTO = animales.Select(a => new AnimalCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue
                    ? CalcularEdad(a.FechaNacimiento.Value)
                    : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado
            }).ToList();

            var viewModel = new DetallesProtectoraViewModel
            {
                Protectora = protectora,
                Animales = animalesDTO
            };

            return View(viewModel);
        }

        public IActionResult ObtenerImagenProtectora(int id)
        {
            var dal = new ProtectoraDAL(_configuration.GetConnectionString("DefaultConnection"));
            var protectora = dal.ObtenerProtectoraPorId(id);

            if (protectora?.Imagen != null)
            {
                return File(protectora.Imagen, "image/jpeg");
            }

            return NotFound();
        }

        public IActionResult EditarListaAnimales()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int protectoraId = int.Parse(userIdClaim.Value);

            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));
            var protectoraDal = new ProtectoraDAL(_configuration.GetConnectionString("DefaultConnection"));

            var animales = protectoraDal.ObtenerAnimalesPorProtectora(protectoraId);

            var animalesDTO = animales.Select(a => new AnimalListCardDTO
            {
                IdAnimal = a.IdAnimal,
                Nombre = a.Nombre,
                Edad = a.FechaNacimiento.HasValue ? CalcularEdad(a.FechaNacimiento.Value) : null,
                Imagen = a.Imagen,
                Adoptado = a.Adoptado,
                TextoAdoptado = a.TextoAdoptado,
                IdSexo = a.FkidSexo
            }).ToList();

            return View(animalesDTO);
        }

        public IActionResult EditorCrearAnimales(int? id)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int protectoraId = int.Parse(userIdClaim.Value);
            var animalDal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));

            EditarAnimalViewModel viewModel;

            if (id.HasValue)
            {
                var animal = animalDal.GetById(id.Value);

                if (animal == null || animal.FkidProtectora != protectoraId)
                {
                    return NotFound();
                }

                viewModel = new EditarAnimalViewModel
                {
                    IdAnimal = animal.IdAnimal,
                    IdProtectora = protectoraId,
                    Nombre = animal.Nombre,
                    FkidTipoAnimal = animal.FkidTipoAnimal,
                    FkidSexo = animal.FkidSexo,
                    FkidTamano = animal.FkidTamano,
                    FkidEstadoSaludAnimal = animal.FkidEstadoSaludAnimal,
                    ChipIdentificacion = animal.ChipIdentificacion,
                    FechaNacimiento = animal.FechaNacimiento,
                    FechaLlegadaAprotectora = animal.FechaLlegadaAprotectora,
                    Adoptado = animal.Adoptado,
                    OtraInfo = animal.OtraInfo,
                    AptitudNinos = animal.AptitudNinos,
                    AptitudOtrosAnimales = animal.AptitudOtrosAnimales,
                    ImagenActual = animal.Imagen,
                    TextoAdoptado = animal.TextoAdoptado
                };

                ViewBag.TienePrincipal = ImageHelper.ExisteImagen(id.Value, "principal", _environment.WebRootPath);
                ViewBag.TieneFoto1 = ImageHelper.ExisteImagen(id.Value, "foto1", _environment.WebRootPath);
                ViewBag.TieneFoto2 = ImageHelper.ExisteImagen(id.Value, "foto2", _environment.WebRootPath);
                ViewBag.TieneFoto3 = ImageHelper.ExisteImagen(id.Value, "foto3", _environment.WebRootPath);
                ViewBag.TieneFoto4 = ImageHelper.ExisteImagen(id.Value, "foto4", _environment.WebRootPath);
            }
            else
            {
                viewModel = new EditarAnimalViewModel
                {
                    IdProtectora = protectoraId
                };

                ViewBag.TienePrincipal = false;
                ViewBag.TieneFoto1 = false;
                ViewBag.TieneFoto2 = false;
                ViewBag.TieneFoto3 = false;
                ViewBag.TieneFoto4 = false;
            }

            var tiposAnimalData = animalDal.ObtenerTiposAnimal();
            var tamanosData = animalDal.ObtenerTamanos();
            var sexosData = animalDal.ObtenerSexos();
            var estadosSaludData = animalDal.ObtenerEstadosSalud();

            viewModel.TiposAnimal = tiposAnimalData.Select(t => new TipoAnimalDTO
            {
                IdTipoAnimal = t.IdTipoAnimal,
                TipoAnimal = t.TipoAnimal
            }).ToList();

            viewModel.Tamanos = tamanosData.Select(t => new TamanoDTO
            {
                IdTamano = t.IdTamano,
                Tamano = t.Tamano
            }).ToList();

            viewModel.Sexos = sexosData.Select(s => new SexoDTO
            {
                IdSexo = s.IdSexo,
                Sexo = s.Sexo
            }).ToList();

            viewModel.EstadosSalud = estadosSaludData.Select(e => new EstadoSaludDTO
            {
                IdEstadoSalud = e.IdEstadoSalud,
                EstadoSalud = e.EstadoSalud
            }).ToList();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarAnimal(
            EditarAnimalViewModel model,
            IFormFile imagenPrincipal,
            IFormFile imagen1,
            IFormFile imagen2,
            IFormFile imagen3,
            IFormFile imagen4)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int protectoraId = int.Parse(userIdClaim.Value);
            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));

            try
            {
                int idAnimal;

                byte[] imagenBytes = null;

                var fileParaBD = imagenPrincipal ?? model.ImagenFile;
                if (fileParaBD != null && fileParaBD.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await fileParaBD.CopyToAsync(memoryStream);
                        imagenBytes = memoryStream.ToArray();
                    }
                }

                string textoAdoptadoNormalizado = string.IsNullOrWhiteSpace(model.TextoAdoptado) ? null : model.TextoAdoptado;

                if (model.IdAnimal.HasValue)
                {
                    var animal = dal.GetById(model.IdAnimal.Value);

                    if (animal == null || animal.FkidProtectora != protectoraId)
                    {
                        return NotFound();
                    }

                    animal.Nombre = model.Nombre;
                    animal.FkidTipoAnimal = model.FkidTipoAnimal;
                    animal.FkidSexo = model.FkidSexo;
                    animal.FkidTamano = model.FkidTamano;
                    animal.FkidEstadoSaludAnimal = model.FkidEstadoSaludAnimal;
                    animal.ChipIdentificacion = model.ChipIdentificacion;
                    animal.FechaNacimiento = model.FechaNacimiento;
                    animal.FechaLlegadaAprotectora = model.FechaLlegadaAprotectora;
                    animal.Adoptado = model.Adoptado;
                    animal.OtraInfo = model.OtraInfo;
                    animal.AptitudNinos = model.AptitudNinos;
                    animal.AptitudOtrosAnimales = model.AptitudOtrosAnimales;
                    animal.TextoAdoptado = textoAdoptadoNormalizado;

                    if (imagenBytes != null)
                    {
                        animal.Imagen = imagenBytes;
                    }

                    dal.ActualizarAnimal(animal);
                    idAnimal = model.IdAnimal.Value;
                    TempData["SuccessMessage"] = "Animal actualizado correctamente";
                }
                else
                {
                    var animal = new Animal
                    {
                        FkidProtectora = protectoraId,
                        Nombre = model.Nombre,
                        FkidTipoAnimal = model.FkidTipoAnimal,
                        FkidSexo = model.FkidSexo,
                        FkidTamano = model.FkidTamano,
                        FkidEstadoSaludAnimal = model.FkidEstadoSaludAnimal,
                        ChipIdentificacion = model.ChipIdentificacion,
                        Imagen = imagenBytes,
                        FechaNacimiento = model.FechaNacimiento,
                        FechaLlegadaAprotectora = model.FechaLlegadaAprotectora,
                        Adoptado = model.Adoptado,
                        OtraInfo = model.OtraInfo,
                        AptitudNinos = model.AptitudNinos,
                        AptitudOtrosAnimales = model.AptitudOtrosAnimales,
                        TextoAdoptado = textoAdoptadoNormalizado
                    };

                    idAnimal = dal.Insert(animal);
                    TempData["SuccessMessage"] = "Animal creado correctamente";
                }

                if (imagenPrincipal != null && imagenPrincipal.Length > 0)
                {
                    await ImageHelper.GuardarImagenAnimal(imagenPrincipal, idAnimal, "principal", _environment.WebRootPath);
                }

                if (imagen1 != null && imagen1.Length > 0)
                {
                    await ImageHelper.GuardarImagenAnimal(imagen1, idAnimal, "foto1", _environment.WebRootPath);
                }

                if (imagen2 != null && imagen2.Length > 0)
                {
                    await ImageHelper.GuardarImagenAnimal(imagen2, idAnimal, "foto2", _environment.WebRootPath);
                }

                if (imagen3 != null && imagen3.Length > 0)
                {
                    await ImageHelper.GuardarImagenAnimal(imagen3, idAnimal, "foto3", _environment.WebRootPath);
                }

                if (imagen4 != null && imagen4.Length > 0)
                {
                    await ImageHelper.GuardarImagenAnimal(imagen4, idAnimal, "foto4", _environment.WebRootPath);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al guardar: {ex.Message}";
                return RedirectToAction("EditorCrearAnimales", new { id = model.IdAnimal });
            }

            return RedirectToAction("EditarListaAnimales");
        }

        [HttpPost]
        public IActionResult EliminarAnimal(int id)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int protectoraId = int.Parse(userIdClaim.Value);
            var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));

            var animal = dal.GetById(id);
            if (animal == null || animal.FkidProtectora != protectoraId)
            {
                return NotFound();
            }

            dal.EliminarAnimal(id);

            string carpetaImagenes = Path.Combine(_environment.WebRootPath, "images", "animales", id.ToString());
            if (Directory.Exists(carpetaImagenes))
            {
                Directory.Delete(carpetaImagenes, true);
            }

            TempData["SuccessMessage"] = "Animal eliminado correctamente";

            return RedirectToAction("EditarListaAnimales");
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

        private List<string> ObtenerFotosAdicionalesProtectora(int idProtectora)
        {
            List<string> fotos = new List<string>();

            string carpetaFotos = Path.Combine(_environment.WebRootPath, "images", "protectoras", idProtectora.ToString());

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
                    fotos.Add($"/images/protectoras/{idProtectora}/{nombreArchivo}");
                }
            }

            return fotos;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ActualizarTextoAdoptado(int id, string textoAdoptado)
        {
            try
            {
                var dal = new AnimalDAL(_configuration.GetConnectionString("DefaultConnection"));
                dal.ActualizarTextoAdoptado(id, textoAdoptado);

                TempData["SuccessMessage"] = "Texto de adopción actualizado.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al actualizar: " + ex.Message;
            }

            return RedirectToAction("EditarListaAnimales");
        }
    }
}