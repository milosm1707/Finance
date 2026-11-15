using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;
using Finansije.Infrastructure.Persistence.Seed;
using Finansije.Application.Abstrakcije;

namespace Finansije.Infrastructure.Persistence;

public class FinansijeDbContext(DbContextOptions<FinansijeDbContext> options)
    : DbContext(options), IFinansijeDbContext
{
    public DbSet<Korisnik> Korisnici => Set<Korisnik>();
    public DbSet<Kategorija> Kategorije => Set<Kategorija>();
    public DbSet<Transakcija> Transakcije => Set<Transakcija>();
    public DbSet<Sef> Sefovi => Set<Sef>();
    public DbSet<SkrivenaKategorija> SkriveneKategorije => Set<SkrivenaKategorija>();

    public DbSet<Kurs> Kursevi => Set<Kurs>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Korisnik>(e =>
        {
            e.ToTable("korisnik");
            e.HasIndex(k => k.Email).IsUnique();
            e.Property(k => k.Email).HasMaxLength(256);
            e.Property(k => k.Ime).HasMaxLength(100);
            e.Property(k => k.Valuta).HasMaxLength(3);
            e.Property(k => k.Uloga).HasConversion<string>().HasMaxLength(20);
        });

        mb.Entity<Kategorija>(e =>
        {
            e.ToTable("kategorija", t => t.HasCheckConstraint(
                "ck_kategorija_tajna_samo_korisnicka",
                "NOT tajna OR korisnik_id IS NOT NULL"));
            e.Property(k => k.Naziv).HasMaxLength(60);
            e.Property(k => k.Tip).HasConversion<string>().HasMaxLength(10);
            e.Property(k => k.Ikonica).HasMaxLength(50);
            e.Property(k => k.Boja).HasMaxLength(7);
            // korisnik ne moze imati dve kategorije istog naziva;
            // NULLS NOT DISTINCT vazi i za podrazumevane kategorije
            e.HasIndex(k => new { k.KorisnikId, k.Naziv }).IsUnique().AreNullsDistinct(false);
            e.HasOne(k => k.Korisnik).WithMany(k => k.Kategorije)
             .HasForeignKey(k => k.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(PodrazumevaneKategorije.Sve);
        });

        mb.Entity<Transakcija>(e =>
        {
            e.ToTable("transakcija", t =>
            {
                t.HasCheckConstraint("ck_transakcija_iznos_pozitivan", "iznos > 0");
                t.HasCheckConstraint("ck_transakcija_kurs_pozitivan", "kurs_rsd > 0");
                t.HasCheckConstraint("ck_transakcija_valuta_format", "valuta ~ '^[A-Z]{3}$'");
            });
            e.Property(t => t.Iznos).HasPrecision(12, 2);
            e.Property(t => t.Valuta).HasMaxLength(3).IsFixedLength();
            e.Property(t => t.KursRsd).HasPrecision(18, 6);
            e.Property(t => t.IznosRsd).HasPrecision(14, 2)
             .HasComputedColumnSql("round(iznos * kurs_rsd, 2)", stored: true);
            e.Property(t => t.Opis).HasMaxLength(500);
            e.HasIndex(t => new { t.KorisnikId, t.Datum });
            e.HasOne(t => t.Korisnik).WithMany(k => k.Transakcije)
             .HasForeignKey(t => t.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.Kategorija).WithMany(k => k.Transakcije)
             .HasForeignKey(t => t.KategorijaId).OnDelete(DeleteBehavior.NoAction);
        });

        mb.Entity<Sef>(e =>
        {
            e.ToTable("sef");
            e.HasKey(s => s.KorisnikId);
            e.HasOne(s => s.Korisnik).WithOne(k => k.Sef)
             .HasForeignKey<Sef>(s => s.KorisnikId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<SkrivenaKategorija>(e =>
        {
            e.ToTable("skrivena_kategorija");
            e.HasKey(s => new { s.KorisnikId, s.KategorijaId });   // korisnik ne moze dvaput sakriti istu
            e.HasOne(s => s.Korisnik).WithMany()
             .HasForeignKey(s => s.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Kategorija).WithMany()
             .HasForeignKey(s => s.KategorijaId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Kurs>(e =>
        {
            e.ToTable("kurs", t => t.HasCheckConstraint("ck_kurs_pozitivan", "rsd_za_jedinicu > 0"));
            e.HasKey(k => new { k.Datum, k.Valuta });
            e.Property(k => k.Valuta).HasMaxLength(3).IsFixedLength();
            e.Property(k => k.RsdZaJedinicu).HasPrecision(18, 6);
        });
    }
}