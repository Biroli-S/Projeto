using Microsoft.AspNetCore.Mvc;

namespace ProjetoUsuario.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}