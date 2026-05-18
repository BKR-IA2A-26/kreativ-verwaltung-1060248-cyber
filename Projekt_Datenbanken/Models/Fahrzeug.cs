using System;
using System.Collections.Generic;

namespace Projekt_Datenbanken.Models;

public partial class Fahrzeug
{
    public int IdFahrzeug { get; set; }

    public int IdHersteller { get; set; }

    public string Modell { get; set; } = null!;

    public int? Kilometerstand { get; set; }

    public short? Erstzulassung { get; set; }

    public decimal Preis { get; set; }

    public string? Status { get; set; }

    public virtual Hersteller IdHerstellerNavigation { get; set; } = null!;

    public virtual ICollection<Kaufvertrag> Kaufvertrags { get; set; } = new List<Kaufvertrag>();

    public virtual ICollection<Probefahrt> Probefahrts { get; set; } = new List<Probefahrt>();
}
