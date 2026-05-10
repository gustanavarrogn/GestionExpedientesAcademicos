using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GestionExpedientesAcademicos.Models;
using GestionExpedientesAcademicos.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionExpedientesAcademicos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalAlumnos = await _context.Alumnos.CountAsync();
            ViewBag.TotalMaterias = await _context.Materias.CountAsync();
            ViewBag.TotalExpedientes = await _context.Expedientes.CountAsync();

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