using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvFi_Sistema_de_Gestión_de_Peluquería.Data;
using EvFi_Sistema_de_Gestión_de_Peluquería.Models;

namespace EvFi_Sistema_de_Gestión_de_Peluquería.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalEstilistas = await _context.Estilistas.CountAsync();
            ViewBag.TotalServicios = await _context.Servicios.CountAsync();
            ViewBag.TotalCitas = await _context.Citas.CountAsync();

            ViewBag.ProximaCita = await _context.Citas
                .Include(c => c.Cliente)
                .Include(c => c.Estilista)
                .Include(c => c.Servicio)
                .OrderBy(c => c.Fecha)
                .FirstOrDefaultAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}