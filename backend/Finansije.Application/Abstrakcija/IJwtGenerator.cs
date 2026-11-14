using Finansije.Domain.Entiteti;

namespace Finansije.Application.Abstrakcije;

public interface IJwtGenerator
{
    (string Token, DateTime Istice) Generisi(Korisnik korisnik);
}