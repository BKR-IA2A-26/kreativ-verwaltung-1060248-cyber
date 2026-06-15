using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Projekt_Datenbanken.Models
{
    public partial class Fahrzeug
    {
        [Key]
        public int IdFahrzeug { get; set; }

        [Required]
        public string Marke { get; set; } = null!;

        [Required]
        public string Modell { get; set; } = null!;

        public int? Erstzulassung { get; set; } // Das ist dein "Baujahr" in der DB

        public decimal Preis { get; set; }

        [Required]
        public string Status { get; set; } = null!;

        public int? IdHersteller { get; set; }

        public int? Kilometerstand { get; set; }

        // Diese Navigationseigenschaften verlangt dein DbContext für die Beziehungen:
        public virtual Hersteller IdHerstellerNavigation { get; set; } = null!;
        public virtual ICollection<Kaufvertrag> Kaufvertrags { get; set; } = new List<Kaufvertrag>();
        public virtual ICollection<Probefahrt> Probefahrts { get; set; } = new List<Probefahrt>();
    }
}