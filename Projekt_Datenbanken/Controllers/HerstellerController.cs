using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class HerstellerController : Controller
    {
        private readonly CrmDbContext _context;
        public HerstellerController(CrmDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["Title"] = "Hersteller";
            var hersteller = _context.Herstellers
                .Include(h => h.Fahrzeugs)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                hersteller = hersteller.Where(h =>
                    h.Name.Contains(searchString) ||
                    (h.Land != null && h.Land.Contains(searchString)));

            return View(await hersteller.OrderBy(h => h.Name).ToListAsync());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Land")] Hersteller hersteller)
        {
            if (ModelState.IsValid)
            {
                _context.Herstellers.Add(hersteller);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdHersteller,Name,Land")] Hersteller hersteller)
        {
            if (id != hersteller.IdHersteller) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Herstellers.Update(hersteller);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var h = await _context.Herstellers.FindAsync(id);
            if (h != null) { _context.Herstellers.Remove(h); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
