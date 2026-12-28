using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class HotelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Book()
        {
            ViewBag.Name = "Landmark";
            ViewBag.Type = "Deluxe";
            TempData["Message"] = "Booking Confirmed";

            return View();
        }

        public IActionResult Confirmation()
        {
            return View();
        }
    }
}
