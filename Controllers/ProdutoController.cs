using Microsoft.AspNetCore.Mvc;
using ProjetoUsuario.Data;
using ProjetoUsuario.Models;

namespace ProjetoUsuario.Controllers
{
    public class ProdutoController : Controller
    {
        private readonly AppDbContext _context;

        public ProdutoController(AppDbContext context)
        {
            _context = context;
        }

        private bool UsuarioLogado() =>
            !string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioLogado"));

        public IActionResult Index()
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            var produtos = _context.Produtos.ToList();
            return View(produtos);
        }

        public IActionResult Buscar(string busca)
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            var produtos = _context.Produtos.AsQueryable();
            if (!string.IsNullOrEmpty(busca))
                produtos = produtos.Where(p => p.Nome.Contains(busca) || p.Codigo.Contains(busca));
            return View(produtos.ToList());
        }

        public IActionResult Cadastrar()
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Produto produto)
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            produto.FuncionarioResponsavel = HttpContext.Session.GetString("UsuarioLogado");
            if (ModelState.IsValid)
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(produto);
        }

        public IActionResult Editar(int id)
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            var produto = _context.Produtos.Find(id);
            if (produto == null) return NotFound();
            return View(produto);
        }

        [HttpPost]
        public IActionResult Editar(Produto produto)
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            if (ModelState.IsValid)
            {
                _context.Produtos.Update(produto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(produto);
        }

        public IActionResult Excluir(int id)
        {
            if (!UsuarioLogado()) return RedirectToAction("Login", "Usuario");
            var produto = _context.Produtos.Find(id);
            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}