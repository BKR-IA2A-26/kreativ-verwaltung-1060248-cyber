using System;
using System.Collections.Generic;

namespace Projekt_Datenbanken.Models;

public partial class Probefahrt
{
    public int IdProbefahrt { get; set; }

    public int IdKunde { get; set; }

    public int IdFahrzeug { get; set; }

    public DateTime Datum { get; set; }

    public virtual Fahrzeug IdFahrzeugNavigation { get; set; } = null!;

    public virtual Kunde IdKundeNavigation { get; set; } = null!;
}
