using System.Linq.Expressions;
using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Finansije.Application.Zajednicko;
using Finansije.Domain;
using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Finansije.Application.Transakcije;

public class TransakcijaServis(IFinansijeDbContext db, ITrenutniKorisnik trenutni, IKursnaLista kursnaLista)
{
    public async Task<StranicaTransakcija> PretraziAsync(TransakcijaFilter f, CancellationToken ct)
    {
        var upit = Moje(trenutni.Id);

        if (f.Od is { } od) upit = upit.Where(x => x.Datum >= od);
        if (f.Do is { } doDatuma) upit = upit.Where(x => x.Datum <= doDatuma);
        if (f.KategorijaId is { } kategorijaId) upit = upit.Where(x => x.KategorijaId == kategorijaId);
        if (f.Tip is { } tip) upit = upit.Where(x => x.Kategorija.Tip == tip);
        if (!string.IsNullOrWhiteSpace(f.Pretraga))
        {
            var pojam = f.Pretraga.Trim().ToLower();
            upit = upit.Where(x => x.Opis != null && x.Opis.ToLower().Contains(pojam));
        }

        var stranica = Math.Max(f.Stranica, 1);
        var velicina = Math.Clamp(f.Velicina, 1, 100);

        var ukupno = await upit.CountAsync(ct);

        // Zbir za ceo filter (sve stranice), grupisano po tipu kategorije
        var sume = await upit
            .GroupBy(x => x.Kategorija.Tip)
            .Select(g => new { Tip = g.Key, Suma = g.Sum(x => x.IznosRsd) })
            .ToListAsync(ct);

        var stavke = await upit
            .OrderByDescending(x => x.Datum).ThenByDescending(x => x.Kreirana)
            .Skip((stranica - 1) * velicina)
            .Take(velicina)
            .Select(UDto)
            .ToListAsync(ct);

        return new StranicaTransakcija(
            stavke, ukupno, stranica, velicina,
            sume.FirstOrDefault(s => s.Tip == TipKategorije.Rashod)?.Suma ?? 0,
            sume.FirstOrDefault(s => s.Tip == TipKategorije.Prihod)?.Suma ?? 0);
    }

    public async Task<TransakcijaDto> VratiAsync(Guid id, CancellationToken ct) =>
        await Moje(trenutni.Id).Where(x => x.Id == id).Select(UDto).SingleOrDefaultAsync(ct)
        ?? throw new PoslovnaGreska("Transakcija ne postoji.", 404);

    public async Task<TransakcijaDto> KreirajAsync(TransakcijaZahtev z, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var (datum, valuta) = ProveriDatumIValutu(z);
        await ProveriKategorijuAsync(z.KategorijaId!.Value, korisnikId, ct);

        var transakcija = new Transakcija
        {
            Id = Guid.NewGuid(),
            KorisnikId = korisnikId,
            KategorijaId = z.KategorijaId.Value,
            Iznos = z.Iznos,
            Valuta = valuta,
            KursRsd = await kursnaLista.RsdZaJedinicuAsync(valuta, datum, ct),
            Datum = datum,
            Opis = string.IsNullOrWhiteSpace(z.Opis) ? null : z.Opis.Trim(),
            Kreirana = DateTime.UtcNow
        };

        db.Transakcije.Add(transakcija);
        await db.SaveChangesAsync(ct);
        return await VratiAsync(transakcija.Id, ct);
    }

    public async Task<TransakcijaDto> IzmeniAsync(Guid id, TransakcijaZahtev z, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var transakcija = await Moje(korisnikId).SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new PoslovnaGreska("Transakcija ne postoji.", 404);

        var (datum, valuta) = ProveriDatumIValutu(z);

        // Kategorija se proverava samo ako se menja (postojeca moze ostati i ako je u medjuvremenu sakrivena)
        if (transakcija.KategorijaId != z.KategorijaId)
            await ProveriKategorijuAsync(z.KategorijaId!.Value, korisnikId, ct);

        // Kurs se ponovo uzima samo kad se promene valuta ili datum
        if (transakcija.Valuta != valuta || transakcija.Datum != datum)
            transakcija.KursRsd = await kursnaLista.RsdZaJedinicuAsync(valuta, datum, ct);

        transakcija.KategorijaId = z.KategorijaId!.Value;
        transakcija.Iznos = z.Iznos;
        transakcija.Valuta = valuta;
        transakcija.Datum = datum;
        transakcija.Opis = string.IsNullOrWhiteSpace(z.Opis) ? null : z.Opis.Trim();

        await db.SaveChangesAsync(ct);
        return await VratiAsync(id, ct);
    }

    public async Task ObrisiAsync(Guid id, CancellationToken ct)
    {
        var obrisano = await Moje(trenutni.Id).Where(x => x.Id == id).ExecuteDeleteAsync(ct);
        if (obrisano == 0)
            throw new PoslovnaGreska("Transakcija ne postoji.", 404);
    }

    // Transakcije ulogovanog korisnika, bez onih u tajnim kategorijama (njih ce prikazivati sef)
    private IQueryable<Transakcija> Moje(Guid korisnikId) =>
        db.Transakcije.Where(x => x.KorisnikId == korisnikId && !x.Kategorija.Tajna);

    private static (DateOnly Datum, string Valuta) ProveriDatumIValutu(TransakcijaZahtev z)
    {
        var datum = z.Datum!.Value;
        if (datum > Datumi.Danas)
            throw new PoslovnaGreska("Datum transakcije ne može biti u budućnosti.");
        return (datum, z.Valuta.Trim().ToUpperInvariant());
    }

    private async Task ProveriKategorijuAsync(Guid kategorijaId, Guid korisnikId, CancellationToken ct)
    {
        var kategorija = await db.Kategorije
            .Where(x => x.Id == kategorijaId && (x.KorisnikId == null || x.KorisnikId == korisnikId))
            .Select(x => new
            {
                x.Tajna,
                Sakrivena = x.KorisnikId == null
                    ? db.SkriveneKategorije.Any(s => s.KorisnikId == korisnikId && s.KategorijaId == x.Id)
                    : x.Arhivirana
            })
            .SingleOrDefaultAsync(ct)
            ?? throw new PoslovnaGreska("Kategorija ne postoji.", 404);

        if (kategorija.Sakrivena)
            throw new PoslovnaGreska("Kategorija je sakrivena. Vratite je da biste je koristili.");
        if (kategorija.Tajna)
            throw new PoslovnaGreska("Unos u tajnu kategoriju biće moguć kroz sef.");
    }

    // Prevodi se direktno u SQL: baza vraca samo kolone koje DTO koristi
    private static readonly Expression<Func<Transakcija, TransakcijaDto>> UDto = x => new TransakcijaDto(
        x.Id, x.KategorijaId, x.Kategorija.Naziv, x.Kategorija.Tip, x.Kategorija.Ikonica, x.Kategorija.Boja,
        x.Iznos, x.Valuta, x.KursRsd, x.IznosRsd, x.Datum, x.Opis);
}