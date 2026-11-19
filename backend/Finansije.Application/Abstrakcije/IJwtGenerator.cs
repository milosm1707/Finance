using Finansije.Domain.Entiteti;

namespace Finansije.Application.Abstrakcije;

public interface IJwtGenerator
{
    (string Token, DateTime Istice) Generisi(Korisnik korisnik);

    (string Token, DateTime Istice) GenerisiSefToken(Guid korisnikId);

    Task<bool> ProveriSefTokenAsync(string token, Guid korisnikId);
}