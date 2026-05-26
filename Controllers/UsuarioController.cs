using Microsoft.AspNetCore.Mvc;
using ProjetoUsuario.Data;
using ProjetoUsuario.Models;

namespace ProjetoUsuario.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;

        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string nomeUsuario, string senha)
        {
            // TESTE TEMPORÁRIO
            if (nomeUsuario == "admin" && senha == "123")
            {
                HttpContext.Session.SetString("UsuarioLogado", "admin");
                HttpContext.Session.SetString("TipoAcesso", "Administrador");
                return RedirectToAction("Index", "Home");
            }

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.NomeUsuario == nomeUsuario && u.Senha == senha);

            if (usuario != null)
            {
                HttpContext.Session.SetString("UsuarioLogado", usuario.NomeUsuario);
                HttpContext.Session.SetString("TipoAcesso", usuario.TipoAcesso);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Erro = "Usuário ou senha inválidos.";
            return View();
        }

        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _context.Usuarios.Add(usuario);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(usuario);
        }

        public IActionResult Sair()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}