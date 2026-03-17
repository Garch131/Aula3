using System.Diagnostics;
using Aula3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aula3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Exemplo()
        {
            return View();
        }
        public IActionResult ExibirPessoa()
        {
            var pessoa = new Pessoa { Nome = "丽莎", Idade = 17};
            return View(pessoa);
        }

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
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
