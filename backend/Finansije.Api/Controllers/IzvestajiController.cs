using Finansije.Application.Izvestaji;
using Finansije.Application.Zajednicko;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finansije.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/izvestaji")]
public class IzvestajiController(IzvestajServis servis) : ControllerBase
{
    // Bez parametara: tekuci mesec
    [HttpGet("pregled")]
    public async Task<ActionResult<PregledDto>> Pregled([FromQuery] int? godina, [FromQuery] int? mesec, CancellationToken ct)
    {
        var danas = Datumi.Danas;
        return Ok(await servis.PregledAsync(godina ?? danas.Year, mesec ?? danas.Month, ct));
    }
}