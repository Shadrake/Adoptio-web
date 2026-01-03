using Microsoft.AspNetCore.Mvc;

namespace ProyectoAnimales.Controllers
{
    public class LegalController : Controller
    {
        public IActionResult AvisoLegal()
        {
            return View();
        }

        public IActionResult PoliticaPrivacidad()
        {
            return View();
        }

        public IActionResult PoliticaCookies()
        {
            return View();
        }

        public IActionResult TerminosCondiciones()
        {
            return View();
        }
    }
}