using Finansije.Application.Transakcije;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finansije.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/transakcije")]
public class TransakcijeController(TransakcijaServis servis) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StranicaTransakcija>> Pretrazi([FromQuery] TransakcijaFilter filter, CancellationToken ct)
        => Ok(await servis.PretraziAsync(filter, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TransakcijaDto>> Vrati(Guid id, CancellationToken ct)
        => Ok(await servis.VratiAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<TransakcijaDto>> Kreiraj(TransakcijaZahtev zahtev, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await servis.KreirajAsync(zahtev, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TransakcijaDto>> Izmeni(Guid id, TransakcijaZahtev zahtev, CancellationToken ct)
        => Ok(await servis.IzmeniAsync(id, zahtev, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Obrisi(Guid id, CancellationToken ct)
    {
        await servis.ObrisiAsync(id, ct);
        return NoContent();
    }
}