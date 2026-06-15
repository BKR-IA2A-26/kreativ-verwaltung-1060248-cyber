using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class ProbefahrtenController : Controller
    {
        private readonly CrmDbContext _context;
        public ProbefahrtenController(CrmDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["Title"] = "Probefahrten";

            var probefahrten = _context.Probefahrts
                .Include(p => p.IdKundeNavigation)
                .Include(p => p.IdFahrzeugNavigation)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                probefahrten = probefahrten.Where(p =>
                    p.IdKundeNavigation.Nachname.Contains(searchString) ||
                    p.IdKundeNavigation.Vorname.Contains(searchString) ||
                    p.IdFahrzeugNavigation.Marke.Contains(searchString) ||
                    p.IdFahrzeugNavigation.Modell.Contains(searchString));

            ViewBag.Kunden    = await _context.Kundes.OrderBy(k => k.Nachname).ToListAsync();
            ViewBag.Fahrzeuge = await _context.Fahrzeugs.OrderBy(f => f.Marke).ToListAsync();

            return View(await probefahrten.OrderByDescending(p => p.Datum).ToListAsync());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdKunde,IdFahrzeug,Datum")] Probefahrt probefahrt)
        {
            if (ModelState.IsValid)
            {
                _context.Probefahrts.Add(probefahrt);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdProbefahrt,IdKunde,IdFahrzeug,Datum")] Probefahrt probefahrt)
        {
            if (id != probefahrt.IdProbefahrt) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Probefahrts.Update(probefahrt);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _context.Probefahrts.FindAsync(id);
            if (p != null) { _context.Probefahrts.Remove(p); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
