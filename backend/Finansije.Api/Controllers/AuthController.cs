using System.Security.Claims;
using Finansije.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Finansije.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthServis auth) : ControllerBase
{
    [HttpPost("registracija")]
    public async Task<ActionResult<AuthOdgovor>> Registracija(RegistracijaZahtev zahtev, CancellationToken ct)
        => Ok(await auth.RegistrujAsync(zahtev, ct));

    [HttpPost("prijava")]
    public async Task<ActionResult<AuthOdgovor>> Prijava(PrijavaZahtev zahtev, CancellationToken ct)
        => Ok(await auth.PrijaviAsync(zahtev, ct));

    [Authorize]
    [HttpGet("ja")]
    public async Task<ActionResult<KorisnikDto>> Ja(CancellationToken ct)
    {
        var id = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        return Ok(await auth.VratiKorisnikaAsync(id, ct));
    }
}