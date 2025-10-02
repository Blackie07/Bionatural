using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BioNatural.Data;
using BioNatural.Models;

namespace BioNatural.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CategoriasController(ApplicationDbContext ctx) => _context = ctx;

        // LISTA con tabla
        public async Task<IActionResult> Index()
        {
            var lista = await _context.Categorias
                                      .Include(c => c.Productos)
                                      .ToListAsync();
            return View(lista);
        }

        // Formulario CREATE
        public IActionResult Create() => View();

        // GUARDAR desde web
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion")] Categoria c)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Add(c);
                await _context.SaveChangesAsync();
                TempData["msg"] = "Categoría guardada y listada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(c);
        }

        // EDITAR
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var c = await _context.Categorias.FindAsync(id);
            return c == null ? NotFound() : View(c);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion")] Categoria c)
        {
            if (id != c.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(c);
                await _context.SaveChangesAsync();
                TempData["msg"] = "Categoría actualizada.";
                return RedirectToAction(nameof(Index));
            }
            return View(c);
        }

        // ELIMINAR
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var c = await _context.Categorias.FirstOrDefaultAsync(m => m.Id == id);
            return c == null ? NotFound() : View(c);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _context.Categorias.FindAsync(id);
            _context.Categorias.Remove(c);
            await _context.SaveChangesAsync();
            TempData["msg"] = "Categoría eliminada.";
            return RedirectToAction(nameof(Index));
        }
    }
}