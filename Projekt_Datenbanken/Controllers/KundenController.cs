using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class KundenController : Controller
    {
        private readonly CrmDbContext _context;
        public KundenController(CrmDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["Title"] = "Kunden";
            var kunden = from k in _context.Kundes select k;

            if (!string.IsNullOrEmpty(searchString))
                kunden = kunden.Where(k =>
                    k.Vorname.Contains(searchString) ||
                    k.Nachname.Contains(searchString) ||
                    (k.Email != null && k.Email.Contains(searchString)));

            return View(await kunden.OrderBy(k => k.Nachname).ThenBy(k => k.Vorname).ToListAsync());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Vorname,Nachname,Email,Telefon")] Kunde kunde)
        {
            if (ModelState.IsValid)
            {
                _context.Kundes.Add(kunde);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdKunde,Vorname,Nachname,Email,Telefon")] Kunde kunde)
        {
            if (id != kunde.IdKunde) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Kundes.Update(kunde);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kunde = await _context.Kundes.FindAsync(id);
            if (kunde != null) { _context.Kundes.Remove(kunde); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
