using Finansije.Application.Kategorije;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finansije.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/kategorije")]
public class KategorijeController(KategorijaServis servis) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<KategorijaDto>>> Sve([FromQuery] bool ukljuciArhivirane, CancellationToken ct)
        => Ok(await servis.SveAsync(ukljuciArhivirane, ct));

    [HttpPost]
    public async Task<ActionResult<KategorijaDto>> Kreiraj(KategorijaZahtev zahtev, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await servis.KreirajAsync(zahtev, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<KategorijaDto>> Izmeni(Guid id, KategorijaZahtev zahtev, CancellationToken ct)
        => Ok(await servis.IzmeniAsync(id, zahtev, ct));

    [HttpPost("{id:guid}/arhiviraj")]
    public async Task<IActionResult> Arhiviraj(Guid id, CancellationToken ct)
    {
        await servis.PostaviArhiviranjeAsync(id, true, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/vrati")]
    public async Task<IActionResult> Vrati(Guid id, CancellationToken ct)
    {
        await servis.PostaviArhiviranjeAsync(id, false, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Obrisi(Guid id, [FromQuery] Guid? premestiU, CancellationToken ct)
    {
        await servis.ObrisiAsync(id, premestiU, ct);
        return NoContent();
    }
}