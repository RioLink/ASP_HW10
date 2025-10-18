using ASP_HW10.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP_HW10.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Submit(ContactForm model)
        {
            return View(model);
        }
    }
}
