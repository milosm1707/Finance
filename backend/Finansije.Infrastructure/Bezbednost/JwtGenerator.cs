using System.Security.Claims;
using System.Text;
using Finansije.Application.Abstrakcije;
using Finansije.Domain.Entiteti;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Finansije.Infrastructure.Bezbednost;

public class JwtGenerator(IOptions<JwtPodesavanja> opcije) : IJwtGenerator
{
    private readonly JwtPodesavanja _p = opcije.Value;

    public (string Token, DateTime Istice) Generisi(Korisnik korisnik)
    {
        var istice = DateTime.UtcNow.AddMinutes(_p.TrajanjeMinuta);
        var kljuc = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_p.Kljuc));

        var opis = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, korisnik.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, korisnik.Email),
                new Claim("role", korisnik.Uloga.ToString())
            ]),
            Expires = istice,
            Issuer = _p.Izdavac,
            Audience = _p.Publika,
            SigningCredentials = new SigningCredentials(kljuc, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(opis), istice);
    }
}