using e_commerce.Context;
using e_commerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace e_commerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EcommerceDbContext _context;

        public HomeController(ILogger<HomeController> logger, EcommerceDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Catálogo para el cliente: lista los productos con stock, con búsqueda por nombre o marca
        public async Task<IActionResult> Index(string? buscar)
        {
            var productos = _context.Productos.Where(p => p.Stock > 0);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                productos = productos.Where(p => p.Nombre.Contains(buscar) || p.Marca.Contains(buscar));
            }

            ViewBag.Buscar = buscar;
            return View(await productos.OrderBy(p => p.Nombre).ToListAsync());
        }

        // Se muestra cuando un usuario logueado entra a una página que no le corresponde (ej: no es Admin)
        public IActionResult AccesoDenegado()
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
