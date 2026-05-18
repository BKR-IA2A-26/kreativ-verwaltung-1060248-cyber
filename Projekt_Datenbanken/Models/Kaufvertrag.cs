using System;
using System.Collections.Generic;

namespace Projekt_Datenbanken.Models;

public partial class Kaufvertrag
{
    public int IdVertrag { get; set; }

    public int IdKunde { get; set; }

    public int IdFahrzeug { get; set; }

    public int IdMitarbeiter { get; set; }

    public DateOnly Kaufdatum { get; set; }

    public decimal Endpreis { get; set; }

    public virtual Fahrzeug IdFahrzeugNavigation { get; set; } = null!;

    public virtual Kunde IdKundeNavigation { get; set; } = null!;

    public virtual Mitarbeiter IdMitarbeiterNavigation { get; set; } = null!;
}
