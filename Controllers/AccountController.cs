using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ProyectoAnimales.Models;
using ProyectoAnimales.Models.ViewModels;

namespace ProyectoAnimales.Controllers
{
    public class AccountController : Controller
    {
        private readonly UsuarioDAL _usuarioDAL;
        private readonly ProtectoraDAL _protectoraDAL;
        private readonly CcaaDAL _CcaaDAL;
        private readonly ProvinciaDAL _ProvinciaDAL;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            _usuarioDAL = new UsuarioDAL(connectionString);
            _protectoraDAL = new ProtectoraDAL(connectionString);
            _CcaaDAL = new CcaaDAL(connectionString);
            _ProvinciaDAL = new ProvinciaDAL(connectionString);
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LoginCliente(string email, string password, bool rememberMe = false)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Por favor, ingresa email y contraseña";
                ViewBag.LoginType = "Cliente";
                ViewBag.Email = email;
                return View("Login");
            }

            var usuario = _usuarioDAL.ObtenerUsuarioPorEmail(email);

            if (usuario == null || !VerificarPassword(password, usuario.PasswordHash, usuario.PasswordSalt))
            {
                ViewBag.ErrorMessage = "Email o contraseña incorrectos";
                ViewBag.LoginType = "Cliente";
                ViewBag.Email = email;
                return View("Login");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, "Cliente")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 30 : 1)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> LoginProtectora(string email, string password, bool rememberMe = false)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Por favor, ingresa email y contraseña";
                ViewBag.LoginType = "Protectora";
                ViewBag.Email = email;
                return View("Login");
            }

            var protectora = _protectoraDAL.ObtenerProtectoraPorEmail(email);

            if (protectora == null || !VerificarPassword(password, protectora.PasswordHash, protectora.PasswordSalt))
            {
                ViewBag.ErrorMessage = "Email o contraseña incorrectos";
                ViewBag.LoginType = "Protectora";
                ViewBag.Email = email;
                return View("Login");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, protectora.IdProtectora.ToString()),
                new Claim(ClaimTypes.Name, protectora.Nombre),
                new Claim(ClaimTypes.Email, protectora.Email),
                new Claim(ClaimTypes.Role, "Protectora")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 30 : 1)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public IActionResult RegistroUsuario()
        {
            return View("RegistroUsuario");
        }

        [HttpGet]
        public IActionResult RegistroProtectora()
        {
            var vm = new ProtectoraRegisterViewModel();

            try
            {
                var CcaaList = _CcaaDAL.GetAll();
                System.Diagnostics.Debug.WriteLine($"====== Ccaa cargadas: {CcaaList.Count} ======");

                foreach (var Ccaa in CcaaList)
                {
                    System.Diagnostics.Debug.WriteLine($"ID: {Ccaa.IdCcaa}, Nombre: {Ccaa.NombreCcaa}");
                }

                ViewBag.Ccaa = CcaaList;
                ViewBag.Provincias = new List<Provincia>();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR al cargar Ccaa: {ex.Message}");
                ViewBag.Ccaa = new List<Ccaa>();
                ViewBag.Provincias = new List<Provincia>();
            }

            return View("RegistroProtectora", vm);
        }

        [HttpPost]
        public IActionResult RegistroUsuario(UsuarioRegisterViewModel model)
        {
            if (_usuarioDAL.EmailExiste(model.Email))
            {
                ModelState.AddModelError("Email", "Este correo electrónico ya está registrado");
            }

            if (!ModelState.IsValid)
            {
                return View("RegistroUsuario", model);
            }

            try
            {
                CreatePasswordHash(model.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

                var usuario = new Usuario
                {
                    Nombre = model.Nombre,
                    Apellidos = model.Apellidos,
                    Telefono = model.Telefono,
                    Email = model.Email,
                    Direccion = model.Direccion,
                    CodigoPostal = model.CodigoPostal,
                    FechaNacimiento = DateOnly.FromDateTime(model.FechaNacimiento),
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt
                };

                _usuarioDAL.RegistrarCliente(usuario);

                TempData["SuccessMessage"] = "¡Registro exitoso! Ya puedes iniciar sesión.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al registrar usuario: {ex.Message}");
                ModelState.AddModelError("", "Ocurrió un error al crear la cuenta. Por favor, inténtalo de nuevo.");
                return View("RegistroUsuario", model);
            }
        }

        [HttpPost]
        public IActionResult RegistroProtectora(ProtectoraRegisterViewModel model)
        {
            if (_usuarioDAL.EmailExiste(model.Email))
            {
                ModelState.AddModelError("Email", "Este correo electrónico ya está registrado");
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToList();

                foreach (var error in errors)
                {
                    System.Diagnostics.Debug.WriteLine($"Campo con error: {error.Field}");
                    foreach (var msg in error.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"  - {msg}");
                    }
                }

                try
                {
                    ViewBag.Ccaa = _CcaaDAL.GetAll();
                }
                catch
                {
                    ViewBag.Ccaa = new List<Ccaa>();
                }

                return View("RegistroProtectora", model);
            }

            try
            {
                CreatePasswordHash(model.Contrasena, out byte[] passwordHash, out byte[] passwordSalt);

                byte[] logoBytes = null;
                if (model.LogoImagen != null && model.LogoImagen.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        model.LogoImagen.CopyTo(memoryStream);
                        logoBytes = memoryStream.ToArray();
                    }
                }

                var protectora = new Protectora
                {
                    Nombre = model.Nombre,
                    Email = model.Email,
                    Direccion = model.Direccion,
                    CodigoPostal = model.CodigoPostal,
                    Nif = model.Nif,
                    NombrePresident = model.NombrePresident,
                    Telefono = model.Telefono,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    Imagen = logoBytes,
                    FKIdProvincia = model.IdProvincia
                };

                _protectoraDAL.RegistrarProtectora(protectora, logoBytes);

                TempData["SuccessMessage"] = "¡Registro exitoso! Ya puedes iniciar sesión.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al registrar protectora: {ex.Message}");
                ModelState.AddModelError("", "Ocurrió un error al crear la cuenta. Por favor, inténtalo de nuevo.");

                try
                {
                    ViewBag.Ccaa = _CcaaDAL.GetAll();
                }
                catch
                {
                    ViewBag.Ccaa = new List<Ccaa>();
                }

                return View("RegistroProtectora", model);
            }
        }

        [HttpGet]
        public IActionResult ObtenerProvinciasPorCcaa(int idCcaa)
        {
            try
            {
                var provincias = _ProvinciaDAL.GetByCcaa(idCcaa);
                return Json(provincias);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener provincias: {ex.Message}");
                return Json(new List<Provincia>());
            }
        }


        [HttpGet]
        public IActionResult EditarUsuario()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login");
            }

            int userId = int.Parse(userIdClaim.Value);
            var usuario = _usuarioDAL.ObtenerUsuarioPorId(userId);

            if (usuario == null)
            {
                return NotFound();
            }

            var viewModel = new EditarUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Apellidos = usuario.Apellidos,
                Telefono = usuario.Telefono,
                Email = usuario.Email,
                Direccion = usuario.Direccion,
                CodigoPostal = usuario.CodigoPostal,
                FechaNacimiento = usuario.FechaNacimiento,
                ImagenActual = usuario.Imagen
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult ActualizarDatosUsuario(EditarUsuarioViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login");
            }

            int userId = int.Parse(userIdClaim.Value);
            var usuario = _usuarioDAL.ObtenerUsuarioPorId(userId);

            if (usuario == null)
            {
                return NotFound();
            }

            usuario.Nombre = model.Nombre;
            usuario.Apellidos = model.Apellidos;
            usuario.Telefono = model.Telefono;
            usuario.Direccion = model.Direccion;
            usuario.CodigoPostal = model.CodigoPostal;
            usuario.FechaNacimiento = model.FechaNacimiento;

            _usuarioDAL.ActualizarUsuario(usuario);

            TempData["SuccessMessage"] = "Datos actualizados correctamente";
            return RedirectToAction("EditarUsuario");
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarCuentaUsuario(EditarUsuarioViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login");
            }

            int userId = int.Parse(userIdClaim.Value);
            var usuario = _usuarioDAL.ObtenerUsuarioPorId(userId);

            if (usuario == null)
            {
                return NotFound();
            }

            usuario.Email = model.Email;

            if (model.ImagenFile != null && model.ImagenFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await model.ImagenFile.CopyToAsync(memoryStream);
                    usuario.Imagen = memoryStream.ToArray();
                }
            }

            _usuarioDAL.ActualizarUsuario(usuario);

            if (!string.IsNullOrEmpty(model.NuevaContrasena))
            {
                if (model.NuevaContrasena != model.ConfirmarContrasena)
                {
                    TempData["ErrorMessage"] = "Las contraseñas no coinciden";
                    return RedirectToAction("EditarUsuario");
                }

                CreatePasswordHash(model.NuevaContrasena, out byte[] passwordHash, out byte[] passwordSalt);
                _usuarioDAL.ActualizarContrasena(userId, passwordHash, passwordSalt);
            }

            TempData["SuccessMessage"] = "Cuenta actualizada correctamente";
            return RedirectToAction("EditarUsuario");
        }


        [HttpGet]
        public IActionResult EditarProtectora()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login");
            }

            int protectoraId = int.Parse(userIdClaim.Value);
            var protectora = _protectoraDAL.ObtenerProtectoraPorId(protectoraId);

            if (protectora == null)
            {
                return NotFound();
            }

            var viewModel = new EditarProtectoraViewModel
            {
                IdProtectora = protectora.IdProtectora,
                Nombre = protectora.Nombre,
                Email = protectora.Email,
                Direccion = protectora.Direccion,
                CodigoPostal = protectora.CodigoPostal,
                Nif = protectora.Nif,
                NombrePresident = protectora.NombrePresident,
                Telefono = protectora.Telefono,
                Descripcion = protectora.Descripcion,
                LinkWeb = protectora.LinkWeb,
                LinkContacto = protectora.LinkContacto,
                NumeroBancario = protectora.NumeroBancario,
                FKIdProvincia = protectora.FKIdProvincia,
                ImagenActual = protectora.Imagen
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult ActualizarDatosProtectora(EditarProtectoraViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login");
            }

            int protectoraId = int.Parse(userIdClaim.Value);
            var protectora = _protectoraDAL.ObtenerProtectoraPorId(protectoraId);

            if (protectora == null)
            {
                return NotFound();
            }

            protectora.Nombre = model.Nombre;
            protectora.Email = model.Email;
            protectora.Direccion = model.Direccion;
            protectora.CodigoPostal = model.CodigoPostal;
            protectora.Nif = model.Nif;
            protectora.NombrePresident = model.NombrePresident;
            protectora.Telefono = model.Telefono;
            protectora.LinkWeb = model.LinkWeb;
            protectora.LinkContacto = model.LinkContacto;
            protectora.NumeroBancario = model.NumeroBancario;

            _protectoraDAL.ActualizarProtectora(protectora);

            TempData["SuccessMessage"] = "Datos actualizados correctamente";
            return RedirectToAction("EditarProtectora");
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarCuentaProtectora(EditarProtectoraViewModel model)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login");
            }

            int protectoraId = int.Parse(userIdClaim.Value);
            var protectora = _protectoraDAL.ObtenerProtectoraPorId(protectoraId);

            if (protectora == null)
            {
                return NotFound();
            }

            protectora.Descripcion = model.Descripcion;

            if (model.ImagenFile != null && model.ImagenFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await model.ImagenFile.CopyToAsync(memoryStream);
                    protectora.Imagen = memoryStream.ToArray();
                }
            }

            _protectoraDAL.ActualizarProtectora(protectora);

            if (!string.IsNullOrEmpty(model.NuevaContrasena))
            {
                if (model.NuevaContrasena != model.ConfirmarContrasena)
                {
                    TempData["ErrorMessage"] = "Las contraseñas no coinciden";
                    return RedirectToAction("EditarProtectora");
                }

                CreatePasswordHash(model.NuevaContrasena, out byte[] passwordHash, out byte[] passwordSalt);
                _protectoraDAL.ActualizarContrasenaProtectora(protectoraId, passwordHash, passwordSalt);
            }

            TempData["SuccessMessage"] = "Cuenta actualizada correctamente";
            return RedirectToAction("EditarProtectora");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        private bool VerificarPassword(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return computedHash.SequenceEqual(passwordHash);
            }
        }
    }
}

