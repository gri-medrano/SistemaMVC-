using Microsoft.AspNetCore.Mvc;

namespace ArticuloMvc.Controllers
{
    public class AppController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}