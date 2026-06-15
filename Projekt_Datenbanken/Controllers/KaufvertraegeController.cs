using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class KaufvertraegeController : Controller
    {
        private readonly CrmDbContext _context;
        public KaufvertraegeController(CrmDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["Title"] = "Kaufverträge";

            var vertraege = _context.Kaufvertrags
                .Include(k => k.IdKundeNavigation)
                .Include(k => k.IdFahrzeugNavigation)
                .Include(k => k.IdMitarbeiterNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                vertraege = vertraege.Where(k =>
                    k.IdKundeNavigation.Nachname.Contains(searchString) ||
                    k.IdKundeNavigation.Vorname.Contains(searchString) ||
                    k.IdFahrzeugNavigation.Marke.Contains(searchString) ||
                    k.IdFahrzeugNavigation.Modell.Contains(searchString));

            ViewBag.Kunden     = await _context.Kundes.OrderBy(k => k.Nachname).ToListAsync();
            ViewBag.Fahrzeuge  = await _context.Fahrzeugs.OrderBy(f => f.Marke).ToListAsync();
            ViewBag.Mitarbeiter = await _context.Mitarbeiters.OrderBy(m => m.Nachname).ToListAsync();

            return View(await vertraege.OrderByDescending(k => k.Kaufdatum).ToListAsync());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdKunde,IdFahrzeug,IdMitarbeiter,Kaufdatum,Endpreis")] Kaufvertrag vertrag)
        {
            if (ModelState.IsValid)
            {
                _context.Kaufvertrags.Add(vertrag);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdVertrag,IdKunde,IdFahrzeug,IdMitarbeiter,Kaufdatum,Endpreis")] Kaufvertrag vertrag)
        {
            if (id != vertrag.IdVertrag) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Kaufvertrags.Update(vertrag);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var v = await _context.Kaufvertrags.FindAsync(id);
            if (v != null) { _context.Kaufvertrags.Remove(v); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
