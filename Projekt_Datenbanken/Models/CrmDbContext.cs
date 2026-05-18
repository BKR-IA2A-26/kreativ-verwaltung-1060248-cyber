using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Projekt_Datenbanken.Models;

public partial class CrmDbContext : DbContext
{
    public CrmDbContext()
    {
    }

    public CrmDbContext(DbContextOptions<CrmDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Fahrzeug> Fahrzeugs { get; set; }

    public virtual DbSet<Hersteller> Herstellers { get; set; }

    public virtual DbSet<Kaufvertrag> Kaufvertrags { get; set; }

    public virtual DbSet<Kunde> Kundes { get; set; }

    public virtual DbSet<Mitarbeiter> Mitarbeiters { get; set; }

    public virtual DbSet<Probefahrt> Probefahrts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=projekt_datenbanken;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.4.3-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Fahrzeug>(entity =>
        {
            entity.HasKey(e => e.IdFahrzeug).HasName("PRIMARY");

            entity.ToTable("fahrzeug");

            entity.HasIndex(e => e.IdHersteller, "ID_Hersteller");

            entity.Property(e => e.IdFahrzeug).HasColumnName("ID_Fahrzeug");
            entity.Property(e => e.Erstzulassung).HasColumnType("year");
            entity.Property(e => e.IdHersteller).HasColumnName("ID_Hersteller");
            entity.Property(e => e.Kilometerstand).HasDefaultValueSql("'0'");
            entity.Property(e => e.Modell).HasMaxLength(100);
            entity.Property(e => e.Preis).HasPrecision(10, 2);
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Verfügbar'")
                .HasColumnType("enum('Verfügbar','Reserviert','Verkauft')");

            entity.HasOne(d => d.IdHerstellerNavigation).WithMany(p => p.Fahrzeugs)
                .HasForeignKey(d => d.IdHersteller)
                .HasConstraintName("fahrzeug_ibfk_1");
        });

        modelBuilder.Entity<Hersteller>(entity =>
        {
            entity.HasKey(e => e.IdHersteller).HasName("PRIMARY");

            entity.ToTable("hersteller");

            entity.Property(e => e.IdHersteller).HasColumnName("ID_Hersteller");
            entity.Property(e => e.Land).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Kaufvertrag>(entity =>
        {
            entity.HasKey(e => e.IdVertrag).HasName("PRIMARY");

            entity.ToTable("kaufvertrag");

            entity.HasIndex(e => e.IdFahrzeug, "ID_Fahrzeug");

            entity.HasIndex(e => e.IdKunde, "ID_Kunde");

            entity.HasIndex(e => e.IdMitarbeiter, "ID_Mitarbeiter");

            entity.Property(e => e.IdVertrag).HasColumnName("ID_Vertrag");
            entity.Property(e => e.Endpreis).HasPrecision(10, 2);
            entity.Property(e => e.IdFahrzeug).HasColumnName("ID_Fahrzeug");
            entity.Property(e => e.IdKunde).HasColumnName("ID_Kunde");
            entity.Property(e => e.IdMitarbeiter).HasColumnName("ID_Mitarbeiter");

            entity.HasOne(d => d.IdFahrzeugNavigation).WithMany(p => p.Kaufvertrags)
                .HasForeignKey(d => d.IdFahrzeug)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kaufvertrag_ibfk_2");

            entity.HasOne(d => d.IdKundeNavigation).WithMany(p => p.Kaufvertrags)
                .HasForeignKey(d => d.IdKunde)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kaufvertrag_ibfk_1");

            entity.HasOne(d => d.IdMitarbeiterNavigation).WithMany(p => p.Kaufvertrags)
                .HasForeignKey(d => d.IdMitarbeiter)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("kaufvertrag_ibfk_3");
        });

        modelBuilder.Entity<Kunde>(entity =>
        {
            entity.HasKey(e => e.IdKunde).HasName("PRIMARY");

            entity.ToTable("kunde");

            entity.HasIndex(e => e.Email, "Email").IsUnique();

            entity.Property(e => e.IdKunde).HasColumnName("ID_Kunde");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nachname).HasMaxLength(50);
            entity.Property(e => e.Telefon).HasMaxLength(20);
            entity.Property(e => e.Vorname).HasMaxLength(50);
        });

        modelBuilder.Entity<Mitarbeiter>(entity =>
        {
            entity.HasKey(e => e.IdMitarbeiter).HasName("PRIMARY");

            entity.ToTable("mitarbeiter");

            entity.Property(e => e.IdMitarbeiter).HasColumnName("ID_Mitarbeiter");
            entity.Property(e => e.Nachname).HasMaxLength(50);
            entity.Property(e => e.Rolle).HasMaxLength(50);
            entity.Property(e => e.Vorname).HasMaxLength(50);
        });

        modelBuilder.Entity<Probefahrt>(entity =>
        {
            entity.HasKey(e => e.IdProbefahrt).HasName("PRIMARY");

            entity.ToTable("probefahrt");

            entity.HasIndex(e => e.IdFahrzeug, "ID_Fahrzeug");

            entity.HasIndex(e => e.IdKunde, "ID_Kunde");

            entity.Property(e => e.IdProbefahrt).HasColumnName("ID_Probefahrt");
            entity.Property(e => e.Datum).HasColumnType("datetime");
            entity.Property(e => e.IdFahrzeug).HasColumnName("ID_Fahrzeug");
            entity.Property(e => e.IdKunde).HasColumnName("ID_Kunde");

            entity.HasOne(d => d.IdFahrzeugNavigation).WithMany(p => p.Probefahrts)
                .HasForeignKey(d => d.IdFahrzeug)
                .HasConstraintName("probefahrt_ibfk_2");

            entity.HasOne(d => d.IdKundeNavigation).WithMany(p => p.Probefahrts)
                .HasForeignKey(d => d.IdKunde)
                .HasConstraintName("probefahrt_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
