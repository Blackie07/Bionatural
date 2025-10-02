using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BioNatural.Data;
using BioNatural.Models;

namespace BioNatural.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .Take(6)
                .ToListAsync();

            return View(productos);
        }
    }
}