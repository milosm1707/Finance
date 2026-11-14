using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Finansije.Domain.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Finansije.Application.Auth;

public class AuthServis(IFinansijeDbContext db, IHesiranjeLozinke hesiranje, IJwtGenerator jwt)
{
    public async Task<AuthOdgovor> RegistrujAsync(RegistracijaZahtev zahtev, CancellationToken ct)
    {
        var email = NormalizujEmail(zahtev.Email);

        if (await db.Korisnici.AnyAsync(k => k.Email == email, ct))
            throw new PoslovnaGreska("Nalog sa ovom email adresom već postoji.", 409);

        var korisnik = new Korisnik
        {
            Id = Guid.NewGuid(),
            Email = email,
            Ime = zahtev.Ime.Trim(),
            LozinkaHash = hesiranje.Hesiraj(zahtev.Lozinka),
            Kreiran = DateTime.UtcNow
        };

        db.Korisnici.Add(korisnik);
        await db.SaveChangesAsync(ct);

        return NapraviOdgovor(korisnik);
    }

    public async Task<AuthOdgovor> PrijaviAsync(PrijavaZahtev zahtev, CancellationToken ct)
    {
        var email = NormalizujEmail(zahtev.Email);
        var korisnik = await db.Korisnici.SingleOrDefaultAsync(k => k.Email == email, ct);

        // Ista poruka za nepostojeci email i pogresnu lozinku,
        // da napadac ne moze da sazna koji nalozi postoje
        if (korisnik is null || !hesiranje.Proveri(zahtev.Lozinka, korisnik.LozinkaHash))
            throw new PoslovnaGreska("Pogrešan email ili lozinka.", 401);

        return NapraviOdgovor(korisnik);
    }

    public async Task<KorisnikDto> VratiKorisnikaAsync(Guid id, CancellationToken ct)
    {
        var korisnik = await db.Korisnici.FindAsync([id], ct)
            ?? throw new PoslovnaGreska("Korisnik ne postoji.", 404);
        return UDto(korisnik);
    }

    private AuthOdgovor NapraviOdgovor(Korisnik korisnik)
    {
        var (token, istice) = jwt.Generisi(korisnik);
        return new AuthOdgovor(token, istice, UDto(korisnik));
    }

    private static KorisnikDto UDto(Korisnik k) =>
        new(k.Id, k.Email, k.Ime, k.Valuta, k.Uloga.ToString());

    private static string NormalizujEmail(string email) => email.Trim().ToLowerInvariant();
}