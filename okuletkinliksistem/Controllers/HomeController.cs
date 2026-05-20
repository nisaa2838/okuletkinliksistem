using Microsoft.AspNetCore.Mvc;
using okuletkinliksistem.Models;
using System.Diagnostics;

namespace okuletkinliksistem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Home page disabled — redirect to Etkinlikler
            return RedirectToAction("Index", "Events");
        }

        public IActionResult Privacy()
        {
            // Privacy page disabled — redirect to Etkinlikler
            return RedirectToAction("Index", "Events");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
