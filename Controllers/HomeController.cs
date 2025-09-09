using System.Diagnostics;
using EduPay_Systems.Models;
using Microsoft.AspNetCore.Mvc;

namespace EduPay_Systems.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        //To show Index (Home) page
        public IActionResult Index()
        {
            return View();
        }
        // To show Login page
        public IActionResult Login()
        {
            return View();
        }
        // To show Signup page
        public IActionResult Signup()
        {
            return View();
        }
        // To show Dashboard page
        public IActionResult NewRequest()
        {
            return View();
        }
        // To show TrackStatus page
        public IActionResult TrackStatus()
        {
            return View();
        }
        // To show History page
        public IActionResult History()
        {
            return View();
        }
        // To show the Admin Dashboard page
        public IActionResult AdminDashboard()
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
