using System.Diagnostics;
using ASP_HW10.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW10.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
