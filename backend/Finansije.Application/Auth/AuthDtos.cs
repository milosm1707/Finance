using System.ComponentModel.DataAnnotations;

namespace Finansije.Application.Auth;

public record RegistracijaZahtev(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(100)] string Ime,
    [Required, MinLength(8), MaxLength(100)] string Lozinka);

public record PrijavaZahtev(
    [Required, EmailAddress] string Email,
    [Required] string Lozinka);

public record KorisnikDto(Guid Id, string Email, string Ime, string Valuta, string Uloga);

public record AuthOdgovor(string Token, DateTime Istice, KorisnikDto Korisnik);