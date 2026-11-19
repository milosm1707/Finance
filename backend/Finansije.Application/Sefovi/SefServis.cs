using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Microsoft.EntityFrameworkCore;
using SefEntitet = Finansije.Domain.Entiteti.Sef;

namespace Finansije.Application.Sefovi;

public class SefServis(IFinansijeDbContext db, ITrenutniKorisnik trenutni, IHesiranjeLozinke hesiranje, IJwtGenerator jwt)
{
    private const int MaksPokusaja = 5;
    private static readonly TimeSpan Blokada = TimeSpan.FromMinutes(15);

    public async Task<SefStatusDto> StatusAsync(CancellationToken ct)
    {
        var sef = await db.Sefovi.FindAsync([trenutni.Id], ct);
        var zakljucanDo = sef?.ZakljucanDo > DateTime.UtcNow ? sef.ZakljucanDo : null;
        return new SefStatusDto(sef is not null, zakljucanDo);
    }

    public async Task PostaviAsync(PostaviPinZahtev z, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        if (await db.Sefovi.AnyAsync(s => s.KorisnikId == korisnikId, ct))
            throw new PoslovnaGreska("Sef je već podešen. PIN se menja resetovanjem.", 409);

        db.Sefovi.Add(new SefEntitet { KorisnikId = korisnikId, PinHash = hesiranje.Hesiraj(z.Pin) });
        await db.SaveChangesAsync(ct);
    }

    public async Task<SefTokenDto> OtkljucajAsync(OtkljucajZahtev z, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var sef = await db.Sefovi.FindAsync([korisnikId], ct)
            ?? throw new PoslovnaGreska("Sef nije podešen.", 404);

        var sada = DateTime.UtcNow;
        if (sef.ZakljucanDo > sada)
        {
            var minuta = (int)Math.Ceiling((sef.ZakljucanDo.Value - sada).TotalMinutes);
            throw new PoslovnaGreska($"Previše pogrešnih pokušaja. Pokušajte ponovo za {minuta} min.", 429);
        }

        if (!hesiranje.Proveri(z.Pin, sef.PinHash))
        {
            sef.NeuspeliPokusaji++;
            if (sef.NeuspeliPokusaji >= MaksPokusaja)
            {
                sef.NeuspeliPokusaji = 0;
                sef.ZakljucanDo = sada.Add(Blokada);
            }
            await db.SaveChangesAsync(ct);

            // 400, a ne 401: frontend 401 tumaci kao istek prijave i odjavljuje korisnika
            throw new PoslovnaGreska("Pogrešan PIN.", 400);
        }

        sef.NeuspeliPokusaji = 0;
        sef.ZakljucanDo = null;
        await db.SaveChangesAsync(ct);

        var (token, istice) = jwt.GenerisiSefToken(korisnikId);
        return new SefTokenDto(token, istice);
    }

    public async Task ResetujAsync(ResetujPinZahtev z, CancellationToken ct)
    {
        var korisnikId = trenutni.Id;
        var korisnik = await db.Korisnici.FindAsync([korisnikId], ct)
            ?? throw new PoslovnaGreska("Korisnik ne postoji.", 404);

        if (!hesiranje.Proveri(z.Lozinka, korisnik.LozinkaHash))
            throw new PoslovnaGreska("Pogrešna lozinka naloga.", 400);

        var sef = await db.Sefovi.FindAsync([korisnikId], ct);
        if (sef is null)
        {
            db.Sefovi.Add(new SefEntitet { KorisnikId = korisnikId, PinHash = hesiranje.Hesiraj(z.NoviPin) });
        }
        else
        {
            sef.PinHash = hesiranje.Hesiraj(z.NoviPin);
            sef.NeuspeliPokusaji = 0;
            sef.ZakljucanDo = null;
        }

        await db.SaveChangesAsync(ct);
    }
}