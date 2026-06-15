using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class FahrzeugeController : Controller
    {
        private readonly CrmDbContext _context;

        public FahrzeugeController(CrmDbContext context)
        {
            _context = context;
        }

        // GET: Fahrzeuge
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["Title"] = "Fahrzeuge";
            var fahrzeuge = from f in _context.Fahrzeugs select f;

            if (!string.IsNullOrEmpty(searchString))
                fahrzeuge = fahrzeuge.Where(s => s.Marke.Contains(searchString) || s.Modell.Contains(searchString));

            ViewBag.Hersteller = await _context.Herstellers.OrderBy(h => h.Name).ToListAsync();
            return View(await fahrzeuge.ToListAsync());
        }

        // POST: Fahrzeuge/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Marke,Modell,Erstzulassung,Preis,Status,Kilometerstand,IdHersteller")] Fahrzeug fahrzeug)
        {
            if (ModelState.IsValid)
            {
                _context.Fahrzeugs.Add(fahrzeug);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Fahrzeuge/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdFahrzeug,Marke,Modell,Erstzulassung,Preis,Status,Kilometerstand,IdHersteller")] Fahrzeug fahrzeug)
        {
            if (id != fahrzeug.IdFahrzeug) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Fahrzeugs.Update(fahrzeug);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Fahrzeugs.Any(e => e.IdFahrzeug == fahrzeug.IdFahrzeug)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Fahrzeuge/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fahrzeug = await _context.Fahrzeugs.FindAsync(id);
            if (fahrzeug != null)
            {
                _context.Fahrzeugs.Remove(fahrzeug);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}