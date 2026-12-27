using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            //List<string> students = new List<string>()
            //{
            //    "Rahul",
            //    "Priya",
            //    "Amit",
            //    "Sneha"
            //};

            //ViewBag.Students = students;

            //ViewData["Name"] = "Rahul";
            //ViewBag.Course = "C#";
            //TempData["Message"] = "Student registered successfully";


            //return RedirectToAction("Details");

            Student student = new Student
            {
                Id = 101,
                Name = "Rahul",
                Course = ".NET",
                Marks = 85
            };
            return View(student);
        }

        public IActionResult Details()
        {
            return View();
        }
    }
}
