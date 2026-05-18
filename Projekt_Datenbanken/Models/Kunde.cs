using System;
using System.Collections.Generic;

namespace Projekt_Datenbanken.Models;

public partial class Kunde
{
    public int IdKunde { get; set; }

    public string Vorname { get; set; } = null!;

    public string Nachname { get; set; } = null!;

    public string? Email { get; set; }

    public string? Telefon { get; set; }

    public virtual ICollection<Kaufvertrag> Kaufvertrags { get; set; } = new List<Kaufvertrag>();

    public virtual ICollection<Probefahrt> Probefahrts { get; set; } = new List<Probefahrt>();
}
