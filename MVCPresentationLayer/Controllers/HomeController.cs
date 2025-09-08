using DataLayer;
using Microsoft.AspNetCore.Mvc;
using MVCPresentationLayer.Models;
using ServiceLayer.ProductManager;
using System.Diagnostics;

namespace MVCPresentationLayer.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private HardwareDBContext hardwareDBContext;


        public HomeController(ILogger<HomeController> logger,HardwareDBContext hardwareDBContext)
        {
            _logger = logger;
            this.hardwareDBContext = hardwareDBContext;

        }

        public IActionResult Index()
        {
            
            return View();

        }

        public IActionResult AboutUs()
        {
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
