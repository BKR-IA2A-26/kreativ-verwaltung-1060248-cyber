using System;
using System.Collections.Generic;

namespace Projekt_Datenbanken.Models;

public partial class Hersteller
{
    public int IdHersteller { get; set; }

    public string Name { get; set; } = null!;

    public string? Land { get; set; }

    public virtual ICollection<Fahrzeug> Fahrzeugs { get; set; } = new List<Fahrzeug>();
}
