using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Finansije.Application.Abstrakcije;
using Finansije.Application.Greske;
using Finansije.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Finansije.Infrastructure.Kursevi;

// Srednji kurs NBS preko javnog Kurs API-ja (kurs.resenje.org).
// Kursevi se cuvaju u tabeli "kurs", pa se spoljni servis za jedan dan poziva samo jednom.
public class KursnaListaNbs(HttpClient http, FinansijeDbContext db, ILogger<KursnaListaNbs> log) : IKursnaLista
{
    private const string Rsd = "RSD";

    public async Task<decimal> RsdZaJedinicuAsync(string valuta, DateOnly datum, CancellationToken ct)
    {
        valuta = valuta.Trim().ToUpperInvariant();
        if (valuta == Rsd) return 1m;

        await ObezbediKurseveAsync(datum, ct);

        var kurs = await db.Kursevi
            .Where(k => k.Datum == datum && k.Valuta == valuta)
            .Select(k => (decimal?)k.RsdZaJedinicu)
            .SingleOrDefaultAsync(ct);

        return kurs ?? throw new PoslovnaGreska($"Kurs za valutu {valuta} nije dostupan.", 400);
    }

    public async Task<IReadOnlyList<string>> DostupneValuteAsync(DateOnly datum, CancellationToken ct)
    {
        await ObezbediKurseveAsync(datum, ct);

        var valute = await db.Kursevi
            .Where(k => k.Datum == datum)
            .Select(k => k.Valuta)
            .OrderBy(v => v)
            .ToListAsync(ct);

        return [Rsd, .. valute];
    }

    private async Task ObezbediKurseveAsync(DateOnly datum, CancellationToken ct)
    {
        if (await db.Kursevi.AnyAsync(k => k.Datum == datum, ct)) return;

        log.LogInformation("Preuzimam kursnu listu NBS za {Datum}", datum);

        KursnaListaOdgovor? odgovor;
        try
        {
            odgovor = await http.GetFromJsonAsync<KursnaListaOdgovor>($"api/v1/rates/{datum:yyyy-MM-dd}", ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            log.LogWarning(ex, "Kursna lista za {Datum} nije dostupna", datum);
            throw new PoslovnaGreska("Kursna lista trenutno nije dostupna. Pokušajte ponovo kasnije.", 503);
        }

        foreach (var s in odgovor?.Rates ?? [])
        {
            if (s.Parity <= 0 || s.ExchangeMiddle <= 0) continue;

            // npr. JPY se objavljuje za 100 jedinica (parity = 100)
            var vrednost = Math.Round(s.ExchangeMiddle / s.Parity, 6);
            var valuta = s.Code.ToUpperInvariant();

            // ON CONFLICT: ako dva zahteva istovremeno preuzimaju isti dan, drugi ne puca
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO kurs (datum, valuta, rsd_za_jedinicu) VALUES ({datum}, {valuta}, {vrednost}) ON CONFLICT DO NOTHING",
                ct);
        }
    }

    internal record KursnaListaOdgovor(
        [property: JsonPropertyName("rates")] List<StavkaKursa> Rates);

    internal record StavkaKursa(
        [property: JsonPropertyName("code")] string Code,
        [property: JsonPropertyName("parity")] decimal Parity,
        [property: JsonPropertyName("exchange_middle")] decimal ExchangeMiddle);
}