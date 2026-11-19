using Finansije.Application.Abstrakcije;
using Finansije.Application.Zajednicko;
using Finansije.Domain;
using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Finansije.Infrastructure.Persistence.Seed;

// Test podaci za razvoj i demonstraciju: tri demo korisnika sa transakcijama za poslednjih ~6 meseci.
// Pokretanje: dotnet run --project Finansije.Api --launch-profile http -- --seed
public static class TestPodaci
{
    public const string DomenDemoNaloga = "@finansije.test";
    public const string DemoLozinka = "Demo12345!";
    private const int BrojMeseci = 6;

    // ID-jevi podrazumevanih kategorija (isti kao u PodrazumevaneKategorije.cs)
    private static readonly Guid Namirnice = K(1), Stanovanje = K(2), Rezije = K(3), Prevoz = K(4),
        Zdravlje = K(5), Odeca = K(6), Zabava = K(7), Obrazovanje = K(8), Pretplate = K(9),
        Pokloni = K(10), OstaliRashodi = K(11),
        Plata = K(101), Stipendija = K(102), Honorari = K(103), OstaliPrihodi = K(105);

    private static Guid K(int broj) => Guid.Parse($"00000000-0000-0000-0000-{broj:D12}");

    public static async Task UbaciAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FinansijeDbContext>();
        var hesiranje = scope.ServiceProvider.GetRequiredService<IHesiranjeLozinke>();
        var kursnaLista = scope.ServiceProvider.GetRequiredService<IKursnaLista>();
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("TestPodaci");

        // 1. Brisanje starih demo naloga; CASCADE brise i njihove kategorije, transakcije i sakrivene kategorije
        var obrisano = await db.Korisnici
            .Where(k => k.Email.EndsWith(DomenDemoNaloga))
            .ExecuteDeleteAsync(ct);
        log.LogInformation("Obrisano starih demo naloga: {Broj}", obrisano);

        var danas = Datumi.Danas;
        var pocetak = new DateOnly(danas.Year, danas.Month, 1).AddMonths(-BrojMeseci);

        // 2. Korisnici
        var milos = NoviKorisnik("milos" + DomenDemoNaloga, "Miloš (demo)", hesiranje);
        var ana = NoviKorisnik("ana" + DomenDemoNaloga, "Ana (demo)", hesiranje);
        var marko = NoviKorisnik("marko" + DomenDemoNaloga, "Marko (demo)", hesiranje);
        db.Korisnici.AddRange(milos, ana, marko);

        // 3. Korisnicke kategorije, tajna kategorija i sakrivena podrazumevana
        var kafa = NovaKategorija(milos.Id, "Kafa", "local_cafe", "#795548");
        var tajna = NovaKategorija(milos.Id, "Pokloni za rođendan", "lock", "#9E9E9E", tajna: true);
        var teretana = NovaKategorija(ana.Id, "Teretana", "fitness_center", "#26A69A");
        db.Kategorije.AddRange(kafa, tajna, teretana);
        db.SkriveneKategorije.Add(new SkrivenaKategorija { KorisnikId = marko.Id, KategorijaId = Odeca });

        // 4. Transakcije (svaki korisnik ima svoje seme, pa su podaci isti pri svakom pokretanju)
        var stavke = new List<Stavka>();
        stavke.AddRange(Student(milos.Id, kafa.Id, tajna.Id, pocetak, danas));
        stavke.AddRange(Zaposlena(ana.Id, teretana.Id, pocetak, danas));
        stavke.AddRange(Minimalan(marko.Id, pocetak, danas));

        foreach (var s in stavke)
        {
            db.Transakcije.Add(new Transakcija
            {
                Id = Guid.NewGuid(),
                KorisnikId = s.KorisnikId,
                KategorijaId = s.KategorijaId,
                Iznos = s.Iznos,
                Valuta = s.Valuta,
                KursRsd = await kursnaLista.RsdZaJedinicuAsync(s.Valuta, s.Datum, ct),
                Datum = s.Datum,
                Opis = s.Opis,
                Kreirana = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync(ct);

        log.LogInformation(
            "Ubaceno: 3 demo korisnika, {Broj} transakcija od {Od} do {Do}. Lozinka za sve naloge: {Lozinka}",
            stavke.Count, pocetak, danas, DemoLozinka);
    }

    // ---------- Profili korisnika ----------

    private static List<Stavka> Student(Guid korisnikId, Guid kafa, Guid tajna, DateOnly pocetak, DateOnly danas)
    {
        var g = new Generator(korisnikId, seme: 1);
        var redniMesec = 0;

        foreach (var m in Meseci(pocetak, danas))
        {
            if (Dan(m, 1, danas) is { } d1) g.Dodaj(Stanovanje, 20000, d1, "Kirija (moj deo)");
            if (Dan(m, 3, danas) is { } d3) g.Dodaj(Prevoz, 1500, d3, "GSP mesečna karta");
            if (Dan(m, 5, danas) is { } d5)
            {
                g.Dodaj(Stipendija, 12000, d5, "Studentska stipendija");
                g.Dodaj(OstaliPrihodi, 15000, d5, "Džeparac od roditelja");
            }
            if (Dan(m, 10, danas) is { } d10)
            {
                g.Dodaj(Pretplate, 599, d10, "Spotify");
                g.Dodaj(Pretplate, 1500, d10, "Mobilni telefon");
            }
            if (Dan(m, 15, danas) is { } d15)
                g.Dodaj(Rezije, Zima(d15) ? g.Iznos(5000, 7000) : g.Iznos(3000, 4000), d15, "Struja i Infostan (moj deo)");
            if (Dan(m, 20, danas) is { } d20 && g.Sansa(0.5))
                g.Dodaj(Honorari, g.Iznos(200, 500, 50), d20, "Honorar: izrada sajta", "EUR");

            if (redniMesec == 2)   // putovanje u Beč, troškovi u evrima
            {
                if (Dan(m, 12, danas) is { } p1)
                {
                    g.Dodaj(Prevoz, 45, p1, "Voz Novi Sad – Beč", "EUR");
                    g.Dodaj(OstaliRashodi, 90, p1, "Hostel u Beču", "EUR");
                }
                if (Dan(m, 13, danas) is { } p2) g.Dodaj(Zabava, 35, p2, "Večera u Beču", "EUR");
            }
            if (redniMesec == 4 && Dan(m, 8, danas) is { } k)
                g.Dodaj(Obrazovanje, 15, k, "Online kurs programiranja", "USD");

            redniMesec++;
        }

        for (var d = pocetak; d <= danas; d = d.AddDays(1))
        {
            if (g.Sansa(0.35)) g.Dodaj(Namirnice, g.Iznos(400, 3500), d, g.Izaberi("Maxi", "Lidl", "Idea", "Univerexport", "Pekara"));
            if (RadniDan(d) && g.Sansa(0.3)) g.Dodaj(kafa, g.Iznos(180, 350), d, "Kafa sa kolegama");
            if (Vikend(d) && g.Sansa(0.5)) g.Dodaj(Zabava, g.Iznos(1200, 5000), d, g.Izaberi("Izlazak", "Bioskop", "Koncert", "Pica sa društvom"));
            if (g.Sansa(0.05)) g.Dodaj(Prevoz, g.Iznos(400, 1200), d, "Taksi");
            if (g.Sansa(0.03)) g.Dodaj(Zdravlje, g.Iznos(300, 2500), d, "Apoteka");
            if (g.Sansa(0.02)) g.Dodaj(Obrazovanje, g.Iznos(800, 3000), d, "Knjige i skripte");
            if (g.Sansa(0.02)) g.Dodaj(Odeca, g.Iznos(2500, 9000), d, g.Izaberi("Patike", "Jakna", "Majica"));
            if (g.Sansa(0.015)) g.Dodaj(Pokloni, g.Iznos(1500, 5000), d, "Poklon za prijatelja");
            if (g.Sansa(0.02)) g.Dodaj(tajna, g.Iznos(2000, 6000), d, "Poklon (iznenađenje)");
        }

        return g.Stavke;
    }

    private static List<Stavka> Zaposlena(Guid korisnikId, Guid teretana, DateOnly pocetak, DateOnly danas)
    {
        var g = new Generator(korisnikId, seme: 2);
        var redniMesec = 0;

        foreach (var m in Meseci(pocetak, danas))
        {
            if (Dan(m, 1, danas) is { } d1) g.Dodaj(Stanovanje, 38000, d1, "Rata stambenog kredita");
            if (Dan(m, 3, danas) is { } d3) g.Dodaj(teretana, 3500, d3, "Članarina za teretanu");
            if (Dan(m, 5, danas) is { } d5) g.Dodaj(Plata, g.Iznos(126000, 132000, 100), d5, "Plata");
            if (Dan(m, 10, danas) is { } d10)
            {
                g.Dodaj(Pretplate, 1199, d10, "Netflix");
                g.Dodaj(Pretplate, 599, d10, "Spotify");
            }
            if (Dan(m, 15, danas) is { } d15)
            {
                g.Dodaj(Rezije, Zima(d15) ? g.Iznos(7000, 9500) : g.Iznos(3500, 5000), d15, "Struja");
                g.Dodaj(Rezije, g.Iznos(3500, 4500), d15, "Infostan");
                g.Dodaj(Rezije, 3200, d15, "Internet i TV");
            }

            if (redniMesec == 3)   // vikend u Trstu, troškovi u evrima
            {
                if (Dan(m, 20, danas) is { } p1) g.Dodaj(OstaliRashodi, 180, p1, "Hotel u Trstu", "EUR");
                if (Dan(m, 21, danas) is { } p2)
                {
                    g.Dodaj(Odeca, 120, p2, "Kupovina u Trstu", "EUR");
                    g.Dodaj(Zabava, 60, p2, "Restoran u Trstu", "EUR");
                }
            }
            if (redniMesec == 1 && Dan(m, 18, danas) is { } h)
                g.Dodaj(Honorari, 15000, h, "Prevod dokumenta");

            redniMesec++;
        }

        for (var d = pocetak; d <= danas; d = d.AddDays(1))
        {
            if (g.Sansa(0.45)) g.Dodaj(Namirnice, g.Iznos(1000, 6000), d, g.Izaberi("Maxi", "Lidl", "Idea", "Mercator", "Pijaca"));
            if (g.Sansa(0.12)) g.Dodaj(Prevoz, g.Iznos(4000, 7000, 100), d, "Gorivo");
            if (Vikend(d) && g.Sansa(0.4)) g.Dodaj(Zabava, g.Iznos(2000, 8000), d, g.Izaberi("Restoran", "Bioskop", "Pozorište"));
            if (g.Sansa(0.05)) g.Dodaj(Odeca, g.Iznos(3000, 15000, 100), d, g.Izaberi("Odeća", "Obuća"));
            if (g.Sansa(0.04)) g.Dodaj(Zdravlje, g.Iznos(500, 4000), d, g.Izaberi("Apoteka", "Stomatolog"));
            if (g.Sansa(0.03)) g.Dodaj(Pokloni, g.Iznos(2000, 7000), d, "Poklon");
        }

        return g.Stavke;
    }

    private static List<Stavka> Minimalan(Guid korisnikId, DateOnly pocetak, DateOnly danas)
    {
        var g = new Generator(korisnikId, seme: 3);

        foreach (var m in Meseci(pocetak, danas))
        {
            if (Dan(m, 1, danas) is { } d1) g.Dodaj(Stanovanje, 30000, d1, "Kirija");
            if (Dan(m, 5, danas) is { } d5) g.Dodaj(Plata, 85000, d5, "Plata");
        }

        for (var d = pocetak; d <= danas; d = d.AddDays(1))
        {
            if (g.Sansa(0.25)) g.Dodaj(Namirnice, g.Iznos(500, 3000), d, g.Izaberi("Maxi", "Lidl"));
            if (g.Sansa(0.1)) g.Dodaj(Prevoz, g.Iznos(100, 300), d, "GSP karta");
        }

        return g.Stavke;
    }

    // ---------- Pomocne metode ----------

    private static Korisnik NoviKorisnik(string email, string ime, IHesiranjeLozinke hesiranje) => new()
    {
        Id = Guid.NewGuid(),
        Email = email,
        Ime = ime,
        LozinkaHash = hesiranje.Hesiraj(DemoLozinka),
        Kreiran = DateTime.UtcNow
    };

    private static Kategorija NovaKategorija(Guid korisnikId, string naziv, string ikonica, string boja, bool tajna = false) => new()
    {
        Id = Guid.NewGuid(),
        KorisnikId = korisnikId,
        Naziv = naziv,
        Tip = TipKategorije.Rashod,
        Ikonica = ikonica,
        Boja = boja,
        Tajna = tajna
    };

    // Prvi dan svakog meseca od pocetka do danas
    private static IEnumerable<DateOnly> Meseci(DateOnly pocetak, DateOnly danas)
    {
        for (var m = pocetak; m <= danas; m = m.AddMonths(1))
            yield return m;
    }

    // Odredjeni dan u mesecu, ili null ako je u buducnosti (31. se svodi na poslednji dan meseca)
    private static DateOnly? Dan(DateOnly mesec, int dan, DateOnly danas)
    {
        var datum = new DateOnly(mesec.Year, mesec.Month, Math.Min(dan, DateTime.DaysInMonth(mesec.Year, mesec.Month)));
        return datum <= danas ? datum : null;
    }

    private static bool Zima(DateOnly d) => d.Month is 11 or 12 or 1 or 2 or 3;
    private static bool Vikend(DateOnly d) => d.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday;
    private static bool RadniDan(DateOnly d) => d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);

    private record Stavka(Guid KorisnikId, Guid KategorijaId, decimal Iznos, string Valuta, DateOnly Datum, string Opis);

    private sealed class Generator(Guid korisnikId, int seme)
    {
        private readonly Random _rnd = new(seme);

        public List<Stavka> Stavke { get; } = [];

        public bool Sansa(double verovatnoca) => _rnd.NextDouble() < verovatnoca;

        // Nasumican iznos zaokruzen na 10 (ili zadati korak), npr. 1.230 umesto 1.227
        public decimal Iznos(int min, int max, int korak = 10) =>
            Math.Round(_rnd.Next(min, max + 1) / (decimal)korak) * korak;

        public string Izaberi(params string[] opcije) => opcije[_rnd.Next(opcije.Length)];

        public void Dodaj(Guid kategorijaId, decimal iznos, DateOnly datum, string opis, string valuta = "RSD") =>
            Stavke.Add(new Stavka(korisnikId, kategorijaId, iznos, valuta, datum, opis));
    }
}