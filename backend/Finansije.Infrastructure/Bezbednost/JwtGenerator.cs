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
    private const string SefPublika = "Finansije.Sef";
    private readonly JwtPodesavanja _p = opcije.Value;

    public (string Token, DateTime Istice) Generisi(Korisnik korisnik) =>
        Napravi(
            [
                new Claim(JwtRegisteredClaimNames.Sub, korisnik.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, korisnik.Email),
                new Claim("role", korisnik.Uloga.ToString())
            ],
            _p.Publika, _p.TrajanjeMinuta);

    // Kratak token samo za sef; druga publika, pa ne vazi kao glavni token
    public (string Token, DateTime Istice) GenerisiSefToken(Guid korisnikId) =>
        Napravi([new Claim(JwtRegisteredClaimNames.Sub, korisnikId.ToString())], SefPublika, _p.SefTrajanjeMinuta);

    public async Task<bool> ProveriSefTokenAsync(string token, Guid korisnikId)
    {
        var rezultat = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = _p.Izdavac,
            ValidAudience = SefPublika,
            IssuerSigningKey = Kljuc(),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        });

        // Token mora da pripada bas ulogovanom korisniku
        return rezultat.IsValid
            && rezultat.Claims.TryGetValue(JwtRegisteredClaimNames.Sub, out var sub)
            && sub?.ToString() == korisnikId.ToString();
    }

    private (string Token, DateTime Istice) Napravi(Claim[] claims, string publika, int trajanjeMinuta)
    {
        var istice = DateTime.UtcNow.AddMinutes(trajanjeMinuta);
        var opis = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = istice,
            Issuer = _p.Izdavac,
            Audience = publika,
            SigningCredentials = new SigningCredentials(Kljuc(), SecurityAlgorithms.HmacSha256)
        };
        return (new JsonWebTokenHandler().CreateToken(opis), istice);
    }

    private SymmetricSecurityKey Kljuc() => new(Encoding.UTF8.GetBytes(_p.Kljuc));
}