using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace WebApplication1.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Name"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Sci-fi";
            ViewData["Duration"] = "169 minutes";
            ViewData["Release Year"] = 2014;

            return View();
        }

        public IActionResult Recommend()
        {
            ViewBag.Movie1 = "Jailer";
            ViewBag.Movie1 = "Shivaji";
            ViewBag.Movie1 = "Robot";
            ViewBag.Movie1 = "Singham";
            ViewBag.Movie1 = "Drishyam";

            return View();
        }
    }
}
