using System.Security.Claims;
using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Finansije.Api.Bezbednost;

public class TrenutniKorisnik(IHttpContextAccessor http) : ITrenutniKorisnik
{
    public Guid Id
    {
        get
        {
            var sub = http.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? throw new PoslovnaGreska("Korisnik nije prijavljen.", 401);
            return Guid.Parse(sub);
        }
    }
}