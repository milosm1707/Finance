using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Finansije.Domain;
using Microsoft.EntityFrameworkCore;

namespace Finansije.Application.Izvestaji;

public class IzvestajServis(IFinansijeDbContext db, ITrenutniKorisnik trenutni, ISefKontekst sef)
{
    private const int BrojMeseci = 6;

    public async Task<PregledDto> PregledAsync(int godina, int mesec, CancellationToken ct)
    {
        if (mesec is < 1 or > 12)
            throw new PoslovnaGreska("Mesec mora biti između 1 i 12.");

        var korisnikId = trenutni.Id;
        var sefOtkljucan = await sef.JeOtkljucanAsync();

        // Ista pravila vidljivosti kao za transakcije: tajne samo uz otkljucan sef
        var moje = db.Transakcije.Where(x => x.KorisnikId == korisnikId && (!x.Kategorija.Tajna || sefOtkljucan));

        var pocetak = new DateOnly(godina, mesec, 1);
        var kraj = pocetak.AddMonths(1);                     // granica je iskljucena: < kraj
        var prethodniPocetak = pocetak.AddMonths(-1);
        var prviOdSest = pocetak.AddMonths(-(BrojMeseci - 1));

        var uMesecu = moje.Where(x => x.Datum >= pocetak && x.Datum < kraj);

        // 1. Zbirovi izabranog meseca po tipu
        var zbirovi = await uMesecu
            .GroupBy(x => x.Kategorija.Tip)
            .Select(g => new { Tip = g.Key, Suma = g.Sum(x => x.IznosRsd), Broj = g.Count() })
            .ToListAsync(ct);

        // 2. Rashodi prethodnog meseca (za poredjenje)
        var rashodPrethodni = await moje
            .Where(x => x.Datum >= prethodniPocetak && x.Datum < pocetak && x.Kategorija.Tip == TipKategorije.Rashod)
            .SumAsync(x => x.IznosRsd, ct);

        // 3. Rashodi izabranog meseca po kategorijama, od najveceg
        var poKategorijama = await uMesecu
            .Where(x => x.Kategorija.Tip == TipKategorije.Rashod)
            .GroupBy(x => new { x.KategorijaId, x.Kategorija.Naziv, x.Kategorija.Boja, x.Kategorija.Ikonica })
            .OrderByDescending(g => g.Sum(x => x.IznosRsd))
            .Select(g => new KategorijaZbirDto(g.Key.KategorijaId, g.Key.Naziv, g.Key.Boja, g.Key.Ikonica, g.Sum(x => x.IznosRsd)))
            .ToListAsync(ct);

        // 4. Rashodi i prihodi po mesecima za poslednjih sest meseci
        var poMesecima = await moje
            .Where(x => x.Datum >= prviOdSest && x.Datum < kraj)
            .GroupBy(x => new { x.Datum.Year, x.Datum.Month, x.Kategorija.Tip })
            .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Tip, Suma = g.Sum(x => x.IznosRsd) })
            .ToListAsync(ct);

        // Meseci bez transakcija dobijaju nule, da grafikon uvek ima svih sest stubica
        var poslednjiMeseci = Enumerable.Range(0, BrojMeseci)
            .Select(i => prviOdSest.AddMonths(i))
            .Select(m => new MesecZbirDto(
                m.Year,
                m.Month,
                poMesecima.Where(p => p.Year == m.Year && p.Month == m.Month && p.Tip == TipKategorije.Rashod).Sum(p => p.Suma),
                poMesecima.Where(p => p.Year == m.Year && p.Month == m.Month && p.Tip == TipKategorije.Prihod).Sum(p => p.Suma)))
            .ToList();

        return new PregledDto(
            godina,
            mesec,
            zbirovi.FirstOrDefault(z => z.Tip == TipKategorije.Rashod)?.Suma ?? 0,
            zbirovi.FirstOrDefault(z => z.Tip == TipKategorije.Prihod)?.Suma ?? 0,
            rashodPrethodni,
            zbirovi.Sum(z => z.Broj),
            poKategorijama,
            poslednjiMeseci);
    }
}