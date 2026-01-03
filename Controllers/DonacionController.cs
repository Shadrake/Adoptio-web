using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProyectoAnimales.DAL;
using ProyectoAnimales.Models;
using System;

namespace ProyectoAnimales.Controllers
{
    public class DonacionController : Controller
    {
        private readonly DonacionDAL _donacionDal;
        private readonly IConfiguration _configuration;

        public DonacionController(IConfiguration configuration)
        {
            _configuration = configuration;
            var conn = configuration.GetConnectionString("DefaultConnection") ?? configuration["ConnectionStrings:DefaultConnection"];
            _donacionDal = new DonacionDAL(conn);
        }

        public IActionResult Pagos()
        {
            return View("Pagos");
        }

        public IActionResult Index(int? protectoraId)
        {
            ViewBag.ProtectoraNombre = "Protectora Ejemplo";
            var model = new Donacion
            {
                FkidProtectora = protectoraId ?? 0,
                Fecha = DateTime.UtcNow
            };

            return View("Donacion", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Donacion model)
        {
            if (!ModelState.IsValid)
            {
                return View("Donacion", model);
            }

            if (model.Fecha == default)
                model.Fecha = DateTime.UtcNow;

            int nuevaId = _donacionDal.InsertarDonacion(model);

            return RedirectToAction("ThankYou");
        }

        [HttpPost]
        public IActionResult AddDonation(int usuarioId, int protectoraId, decimal cantidad, DateTime? fecha = null, bool anonima = false)
        {
            var donacion = new Donacion
            {
                FkidUsuario = usuarioId,
                FkidProtectora = protectoraId,
                CantidadDinero = cantidad,
                Fecha = fecha ?? DateTime.UtcNow,
                Anonima = anonima
            };

            int id = _donacionDal.InsertarDonacion(donacion);
            return Ok(new { IdDonacion = id });
        }

        public IActionResult ThankYou()
        {
            return View();
        }

        public IActionResult Donacion(int? protectoraId)
        {
            if (protectoraId.HasValue)
            {
                var dal = new ProtectoraDAL(_configuration.GetConnectionString("DefaultConnection"));
                var protectora = dal.ObtenerProtectoraPorId(protectoraId.Value);
                if (protectora != null)
                {
                    ViewBag.Protectoras = new[] { protectora };
                    ViewBag.ProtectoraImage = protectora.Imagen;
                }
            }

            return View("Donacion");
        }
    }
}
