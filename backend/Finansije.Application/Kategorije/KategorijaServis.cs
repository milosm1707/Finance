using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Finansije.Application.Kategorije;

public class KategorijaServis(IFinansijeDbContext db, ITrenutniKorisnik trenutni, ISefKontekst sef)
{
    public async Task<List<KategorijaDto>> SveAsync(bool ukljuciArhivirane, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var sefOtkljucan = await sef.JeOtkljucanAsync();

        var upit = db.Kategorije
            .Where(k => (k.KorisnikId == null || k.KorisnikId == korisnikId) && (!k.Tajna || sefOtkljucan))
            .Select(k => new
            {
                Kategorija = k,
                Arhivirana = k.KorisnikId == null
                    ? db.SkriveneKategorije.Any(s => s.KorisnikId == korisnikId && s.KategorijaId == k.Id)
                    : k.Arhivirana
            });

        if (!ukljuciArhivirane)
            upit = upit.Where(x => !x.Arhivirana);

        return await upit
            .OrderBy(x => x.Kategorija.Tip).ThenBy(x => x.Kategorija.Naziv)
            .Select(x => new KategorijaDto(
                x.Kategorija.Id, x.Kategorija.Naziv, x.Kategorija.Tip,
                x.Kategorija.Ikonica, x.Kategorija.Boja,
                x.Kategorija.KorisnikId == null, x.Kategorija.Tajna, x.Arhivirana))
            .ToListAsync(ct);
    }

    public async Task<KategorijaDto> KreirajAsync(KategorijaZahtev zahtev, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var naziv = zahtev.Naziv.Trim();

        if (zahtev.Tajna && !await sef.JeOtkljucanAsync())
            throw new PoslovnaGreska("Tajna kategorija može da se napravi samo dok je sef otključan.", 403);

        await ProveriJedinstvenNazivAsync(korisnikId, naziv, izuzmiId: null, ct);

        var kategorija = new Kategorija
        {
            Id = Guid.NewGuid(),
            KorisnikId = korisnikId,
            Naziv = naziv,
            Tip = zahtev.Tip!.Value,
            Ikonica = zahtev.Ikonica,
            Boja = zahtev.Boja,
            Tajna = zahtev.Tajna
        };

        db.Kategorije.Add(kategorija);
        await db.SaveChangesAsync(ct);
        return UDto(kategorija);
    }

    public async Task<KategorijaDto> IzmeniAsync(Guid id, KategorijaZahtev zahtev, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var kategorija = await NadjiSvojuAsync(id, korisnikId, ct);
        var naziv = zahtev.Naziv.Trim();

        if (zahtev.Tajna && !kategorija.Tajna && !await sef.JeOtkljucanAsync())
            throw new PoslovnaGreska("Kategorija može da postane tajna samo dok je sef otključan.", 403);

        await ProveriJedinstvenNazivAsync(korisnikId, naziv, izuzmiId: id, ct);

        if (kategorija.Tip != zahtev.Tip!.Value &&
            await db.Transakcije.AnyAsync(t => t.KategorijaId == id, ct))
            throw new PoslovnaGreska("Tip kategorije ne može da se promeni jer kategorija već ima transakcije.", 409);

        kategorija.Naziv = naziv;
        kategorija.Tip = zahtev.Tip.Value;
        kategorija.Ikonica = zahtev.Ikonica;
        kategorija.Boja = zahtev.Boja;
        kategorija.Tajna = zahtev.Tajna;

        await db.SaveChangesAsync(ct);
        return UDto(kategorija);
    }

    public async Task PostaviArhiviranjeAsync(Guid id, bool arhivirana, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var kategorija = await NadjiVidljivuAsync(id, korisnikId, ct);

        if (kategorija.KorisnikId is not null)
        {
            kategorija.Arhivirana = arhivirana;
        }
        else
        {
            var skrivena = await db.SkriveneKategorije
                .SingleOrDefaultAsync(s => s.KorisnikId == korisnikId && s.KategorijaId == id, ct);

            if (arhivirana && skrivena is null)
                db.SkriveneKategorije.Add(new SkrivenaKategorija { KorisnikId = korisnikId, KategorijaId = id });
            else if (!arhivirana && skrivena is not null)
                db.SkriveneKategorije.Remove(skrivena);
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task ObrisiAsync(Guid id, Guid? premestiU, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var kategorija = await NadjiSvojuAsync(id, korisnikId, ct);
        var brojTransakcija = await db.Transakcije.CountAsync(t => t.KategorijaId == id, ct);

        if (brojTransakcija > 0 && premestiU is null)
            throw new PoslovnaGreska(
                $"Kategorija ima {brojTransakcija} transakcija. Sakrijte je ili prebacite transakcije u drugu kategoriju.", 409);

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        if (brojTransakcija > 0)
        {
            var cilj = await NadjiVidljivuAsync(premestiU!.Value, korisnikId, ct);

            if (cilj.Id == id) throw new PoslovnaGreska("Ciljna kategorija mora biti druga kategorija.");
            if (cilj.Tip != kategorija.Tip) throw new PoslovnaGreska("Ciljna kategorija mora biti istog tipa (rashod/prihod).");
            if (await JeSakrivenaAsync(cilj, korisnikId, ct)) throw new PoslovnaGreska("Ciljna kategorija je sakrivena.");

            await db.Transakcije
                .Where(t => t.KategorijaId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.KategorijaId, cilj.Id), ct);
        }

        await db.Kategorije.Where(k => k.Id == id).ExecuteDeleteAsync(ct);
        await tx.CommitAsync(ct);
    }

    // Samo korisnikove kategorije; tajne samo uz otkljucan sef; ostalo -> 404
    private async Task<Kategorija> NadjiSvojuAsync(Guid id, Guid korisnikId, CancellationToken ct)
    {
        var sefOtkljucan = await sef.JeOtkljucanAsync();
        return await db.Kategorije.SingleOrDefaultAsync(k =>
                k.Id == id && k.KorisnikId == korisnikId && (!k.Tajna || sefOtkljucan), ct)
            ?? throw new PoslovnaGreska("Kategorija ne postoji ili ne može da se menja.", 404);
    }

    // Podrazumevane + korisnikove; tajne samo uz otkljucan sef; tudje -> 404
    private async Task<Kategorija> NadjiVidljivuAsync(Guid id, Guid korisnikId, CancellationToken ct)
    {
        var sefOtkljucan = await sef.JeOtkljucanAsync();
        return await db.Kategorije.SingleOrDefaultAsync(k =>
                k.Id == id && (k.KorisnikId == null || k.KorisnikId == korisnikId) && (!k.Tajna || sefOtkljucan), ct)
            ?? throw new PoslovnaGreska("Kategorija ne postoji.", 404);
    }

    private async Task<bool> JeSakrivenaAsync(Kategorija k, Guid korisnikId, CancellationToken ct) =>
        k.KorisnikId is null
            ? await db.SkriveneKategorije.AnyAsync(s => s.KorisnikId == korisnikId && s.KategorijaId == k.Id, ct)
            : k.Arhivirana;

    private async Task ProveriJedinstvenNazivAsync(Guid korisnikId, string naziv, Guid? izuzmiId, CancellationToken ct)
    {
        var maliNaziv = naziv.ToLower();
        var zauzet = await db.Kategorije.AnyAsync(k =>
            (k.KorisnikId == null || k.KorisnikId == korisnikId) &&
            k.Id != izuzmiId &&
            k.Naziv.ToLower() == maliNaziv, ct);

        if (zauzet)
            throw new PoslovnaGreska($"Kategorija \"{naziv}\" već postoji.", 409);
    }

    private static KategorijaDto UDto(Kategorija k) =>
        new(k.Id, k.Naziv, k.Tip, k.Ikonica, k.Boja, k.KorisnikId == null, k.Tajna, k.Arhivirana);
}