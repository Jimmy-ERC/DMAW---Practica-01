using DMAW___Practica_01.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DMAW___Practica_01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.nombre = "Jimmy Ernesto Ramos Castaneda";
            ViewBag.carrera = "Ingenieria en Desarrollo de Software";
            ViewBag.asignatura = "Desarrollo de Aplicaciones Multiplataforma Web";

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
