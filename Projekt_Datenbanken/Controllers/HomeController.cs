using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_Datenbanken.Models;

namespace Projekt_Datenbanken.Controllers
{
    public class HomeController : Controller
    {
        private readonly CrmDbContext _context;

        public HomeController(CrmDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard";

            ViewBag.AnzahlFahrzeuge       = await _context.Fahrzeugs.CountAsync();
            ViewBag.AnzahlKunden          = await _context.Kundes.CountAsync();
            ViewBag.AnzahlMitarbeiter     = await _context.Mitarbeiters.CountAsync();
            ViewBag.AnzahlHersteller      = await _context.Herstellers.CountAsync();
            ViewBag.AnzahlVertraege       = await _context.Kaufvertrags.CountAsync();
            ViewBag.AnzahlProbefahrten    = await _context.Probefahrts.CountAsync();
            ViewBag.VerfügbareFahrzeuge   = await _context.Fahrzeugs.CountAsync(f => f.Status == "Verfügbar");
            ViewBag.ReservierteFahrzeuge  = await _context.Fahrzeugs.CountAsync(f => f.Status == "Reserviert");
            ViewBag.VerkaufteFahrzeuge    = await _context.Fahrzeugs.CountAsync(f => f.Status == "Verkauft");
            ViewBag.UmsatzGesamt          = await _context.Kaufvertrags.SumAsync(k => (decimal?)k.Endpreis) ?? 0m;

            var heute = DateOnly.FromDateTime(DateTime.Today);
            ViewBag.UmsatzMonat = await _context.Kaufvertrags
                .Where(k => k.Kaufdatum.Year == heute.Year && k.Kaufdatum.Month == heute.Month)
                .SumAsync(k => (decimal?)k.Endpreis) ?? 0m;

            ViewBag.LetzteVertraege = await _context.Kaufvertrags
                .Include(k => k.IdKundeNavigation)
                .Include(k => k.IdFahrzeugNavigation)
                .Include(k => k.IdMitarbeiterNavigation)
                .OrderByDescending(k => k.Kaufdatum)
                .Take(5)
                .ToListAsync();

            ViewBag.LetzteProbefahrten = await _context.Probefahrts
                .Include(p => p.IdKundeNavigation)
                .Include(p => p.IdFahrzeugNavigation)
                .OrderByDescending(p => p.Datum)
                .Take(5)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
