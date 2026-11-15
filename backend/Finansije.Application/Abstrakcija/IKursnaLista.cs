namespace Finansije.Application.Abstrakcije;

public interface IKursnaLista
{
    // Koliko RSD vredi 1 jedinica valute na dati dan (za RSD uvek 1)
    Task<decimal> RsdZaJedinicuAsync(string valuta, DateOnly datum, CancellationToken ct);

    // Valute za koje postoji kurs na dati dan, ukljucujuci RSD
    Task<IReadOnlyList<string>> DostupneValuteAsync(DateOnly datum, CancellationToken ct);
}