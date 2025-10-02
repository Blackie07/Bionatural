using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BioNatural.Data;
using BioNatural.Models;

namespace BioNatural.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProveedoresController(ApplicationDbContext ctx) => _context = ctx;

        // Lista
        public async Task<IActionResult> Index() =>
            View(await _context.Proveedores.ToListAsync());

        // Formulario
        public IActionResult Create() => View();

        // Guardar desde WEB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Email,Telefono,Direccion")] Proveedor p)
        {
            if (ModelState.IsValid)
            {
                _context.Proveedores.Add(p);
                await _context.SaveChangesAsync();   // ← graba en BD
                TempData["msg"] = "Proveedor guardado desde la web y listado.";
                return RedirectToAction(nameof(Index)); // ← lista después
            }
            return View(p);
        }
    }
}