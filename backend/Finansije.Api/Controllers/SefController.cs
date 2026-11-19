using Finansije.Application.Sefovi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finansije.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/sef")]
public class SefController(SefServis servis) : ControllerBase
{
    [HttpGet("status")]
    public async Task<ActionResult<SefStatusDto>> Status(CancellationToken ct)
        => Ok(await servis.StatusAsync(ct));

    [HttpPost("pin")]
    public async Task<IActionResult> PostaviPin(PostaviPinZahtev zahtev, CancellationToken ct)
    {
        await servis.PostaviAsync(zahtev, ct);
        return NoContent();
    }

    [HttpPost("otkljucaj")]
    public async Task<ActionResult<SefTokenDto>> Otkljucaj(OtkljucajZahtev zahtev, CancellationToken ct)
        => Ok(await servis.OtkljucajAsync(zahtev, ct));

    [HttpPost("resetuj-pin")]
    public async Task<IActionResult> ResetujPin(ResetujPinZahtev zahtev, CancellationToken ct)
    {
        await servis.ResetujAsync(zahtev, ct);
        return NoContent();
    }
}