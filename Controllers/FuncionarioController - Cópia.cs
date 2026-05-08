using System.Diagnostics;
using atividade.Models;
using Microsoft.AspNetCore.Mvc;

namespace atividade.Controllers
{
    public class FuncionarioController : Controller
    {
        private readonly ILogger<AgenciaController> _logger;

        public FuncionarioController(ILogger<AgenciaController> logger)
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
