using System;
using System.Collections.Generic;

namespace Projekt_Datenbanken.Models;

public partial class Mitarbeiter
{
    public int IdMitarbeiter { get; set; }

    public string Vorname { get; set; } = null!;

    public string Nachname { get; set; } = null!;

    public string? Rolle { get; set; }

    public virtual ICollection<Kaufvertrag> Kaufvertrags { get; set; } = new List<Kaufvertrag>();
}
