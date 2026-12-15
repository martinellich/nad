using System.Text;
using Microsoft.EntityFrameworkCore;
using Nad.Web.Domain;

namespace Nad.Web.Data;

public class NadDbContext(DbContextOptions<NadDbContext> options) : DbContext(options)
{
    public DbSet<Gemeinde> Gemeinden => Set<Gemeinde>();
    public DbSet<Person> Personen => Set<Person>();
    public DbSet<Adressmutation> Adressmutationen => Set<Adressmutation>();
    public DbSet<BerechtigteStelle> BerechtigteStellen => Set<BerechtigteStelle>();
    public DbSet<Zweck> Zwecke => Set<Zweck>();
    public DbSet<Benutzer> Benutzer => Set<Benutzer>();
    public DbSet<Protokolleintrag> Protokolleintraege => Set<Protokolleintrag>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Gemeinde>(e =>
        {
            e.ToTable("gemeinde");
            e.HasKey(g => g.BfsNummer);
            e.Property(g => g.BfsNummer).ValueGeneratedNever();
            e.Property(g => g.Name).HasMaxLength(100);
            e.Property(g => g.Kanton).HasMaxLength(2);
        });

        b.Entity<Person>(e =>
        {
            e.ToTable("person", t => t.HasCheckConstraint("ck_person_postleitzahl", "postleitzahl BETWEEN 1000 AND 9999"));
            e.HasIndex(p => p.AhvNummer).IsUnique();
            e.Property(p => p.AhvNummer).HasMaxLength(16);
            e.Property(p => p.Name).HasMaxLength(100);
            e.Property(p => p.Vorname).HasMaxLength(100);
            e.Property(p => p.Strasse).HasMaxLength(100);
            e.Property(p => p.Hausnummer).HasMaxLength(10);
            e.Property(p => p.Ort).HasMaxLength(100);
            e.Property(p => p.WohnsitzStatus).HasConversion<string>().HasMaxLength(20);
            e.HasOne(p => p.WohnsitzgemeindeRef).WithMany().HasForeignKey(p => p.Wohnsitzgemeinde);
        });

        b.Entity<Adressmutation>(e =>
        {
            e.ToTable("adressmutation", t => t.HasCheckConstraint("ck_adressmutation_adresse",
                "(mutationsart IN ('Zuzug','Umzug') AND strasse IS NOT NULL AND postleitzahl IS NOT NULL AND ort IS NOT NULL) " +
                "OR (mutationsart = 'Wegzug' AND strasse IS NULL AND hausnummer IS NULL AND postleitzahl IS NULL AND ort IS NULL)"));
            e.Property(m => m.Mutationsart).HasConversion<string>().HasMaxLength(10);
            e.Property(m => m.Strasse).HasMaxLength(100);
            e.Property(m => m.Hausnummer).HasMaxLength(10);
            e.Property(m => m.Ort).HasMaxLength(100);
            e.HasOne<Gemeinde>().WithMany().HasForeignKey(m => m.Gemeinde);
        });

        b.Entity<BerechtigteStelle>(e =>
        {
            e.ToTable("berechtigte_stelle");
            e.HasIndex(s => s.Name).IsUnique();
            e.Property(s => s.Name).HasMaxLength(200);
            e.Property(s => s.Ebene).HasConversion<string>().HasMaxLength(10);
            e.HasMany(s => s.Zwecke).WithMany(z => z.Stellen).UsingEntity(
                "stelle_zweck",
                r => r.HasOne(typeof(Zweck)).WithMany().HasForeignKey("zweck_id"),
                l => l.HasOne(typeof(BerechtigteStelle)).WithMany().HasForeignKey("berechtigte_stelle_id"),
                j =>
                {
                    j.HasKey("berechtigte_stelle_id", "zweck_id");
                    j.HasData(Stammdaten.StelleZweck);
                });
        });

        b.Entity<Zweck>(e =>
        {
            e.ToTable("zweck");
            e.HasIndex(z => z.Bezeichnung).IsUnique();
            e.Property(z => z.Bezeichnung).HasMaxLength(200);
            e.Property(z => z.Grundlage).HasMaxLength(200);
        });

        b.Entity<Benutzer>(e =>
        {
            e.ToTable("benutzer", t => t.HasCheckConstraint("ck_benutzer_rolle",
                "(rolle = 'Sachbearbeitende' AND berechtigte_stelle_id IS NOT NULL AND bfs_nummer IS NULL) " +
                "OR (rolle = 'Einwohnerregister' AND bfs_nummer IS NOT NULL AND berechtigte_stelle_id IS NULL) " +
                "OR (rolle = 'Datenschutzverantwortliche' AND bfs_nummer IS NULL AND berechtigte_stelle_id IS NULL)"));
            e.HasIndex(u => u.Benutzername).IsUnique();
            e.Property(u => u.Benutzername).HasMaxLength(50);
            e.Property(u => u.Name).HasMaxLength(200);
            e.Property(u => u.Rolle).HasConversion<string>().HasMaxLength(30);
            e.HasOne<Gemeinde>().WithMany().HasForeignKey(u => u.BfsNummer);
        });

        b.Entity<Protokolleintrag>(e =>
        {
            e.ToTable("protokolleintrag", t =>
            {
                t.HasCheckConstraint("ck_protokolleintrag_treffer", "anzahl_treffer BETWEEN 0 AND 1000000");
                t.HasCheckConstraint("ck_protokolleintrag_person", "(person_id IS NOT NULL) = (anzahl_treffer = 1)");
            });
            e.Property(p => p.Identifikationsmerkmale).HasMaxLength(300);
            e.HasIndex(p => p.Zeitpunkt);
        });

        b.Entity<Gemeinde>().HasData(Stammdaten.Gemeinden);
        b.Entity<BerechtigteStelle>().HasData(Stammdaten.Stellen);
        b.Entity<Zweck>().HasData(Stammdaten.Zwecke);
        b.Entity<Benutzer>().HasData(Stammdaten.Benutzer);

        SnakeCase(b);
    }

    private static void SnakeCase(ModelBuilder b)
    {
        foreach (var entity in b.Model.GetEntityTypes())
            foreach (var property in entity.GetProperties())
                if (property.GetColumnName() == property.Name)
                    property.SetColumnName(ToSnake(property.Name));
        // Die Wohnsitzgemeinde heisst im Entity Model so; die Navigation braucht keinen eigenen Spaltennamen.
    }

    private static string ToSnake(string name)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            if (char.IsUpper(name[i]) && i > 0) sb.Append('_');
            sb.Append(char.ToLowerInvariant(name[i]));
        }
        return sb.ToString();
    }
}
