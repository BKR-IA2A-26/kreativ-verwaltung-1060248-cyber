using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class MitarbeiterController : Controller
    {
        private readonly CrmDbContext _context;
        public MitarbeiterController(CrmDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["Title"] = "Mitarbeiter";
            var mitarbeiter = from m in _context.Mitarbeiters select m;

            if (!string.IsNullOrEmpty(searchString))
                mitarbeiter = mitarbeiter.Where(m =>
                    m.Vorname.Contains(searchString) ||
                    m.Nachname.Contains(searchString) ||
                    (m.Rolle != null && m.Rolle.Contains(searchString)));

            return View(await mitarbeiter.OrderBy(m => m.Nachname).ToListAsync());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Vorname,Nachname,Rolle")] Mitarbeiter mitarbeiter)
        {
            if (ModelState.IsValid)
            {
                _context.Mitarbeiters.Add(mitarbeiter);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMitarbeiter,Vorname,Nachname,Rolle")] Mitarbeiter mitarbeiter)
        {
            if (id != mitarbeiter.IdMitarbeiter) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Mitarbeiters.Update(mitarbeiter);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _context.Mitarbeiters.FindAsync(id);
            if (m != null) { _context.Mitarbeiters.Remove(m); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
