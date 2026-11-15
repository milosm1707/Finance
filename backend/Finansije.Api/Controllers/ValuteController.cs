using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Finansije.Application.Zajednicko;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finansije.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/valute")]
public class ValuteController(IKursnaLista kursnaLista) : ControllerBase
{
    // Lista valuta za padajuci meni pri unosu transakcije
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<string>>> Sve(CancellationToken ct)
        => Ok(await kursnaLista.DostupneValuteAsync(Datumi.Danas, ct));

    // Kurs valute na dati dan (podrazumevano danas)
    [HttpGet("kurs")]
    public async Task<IActionResult> Kurs([FromQuery] string valuta, [FromQuery] DateOnly? datum, CancellationToken ct)
    {
        var dan = datum ?? Datumi.Danas;
        if (dan > Datumi.Danas)
            throw new PoslovnaGreska("Kurs za budući datum nije poznat.");

        var kurs = await kursnaLista.RsdZaJedinicuAsync(valuta, dan, ct);
        return Ok(new { valuta = valuta.ToUpperInvariant(), datum = dan, rsdZaJedinicu = kurs });
    }
}