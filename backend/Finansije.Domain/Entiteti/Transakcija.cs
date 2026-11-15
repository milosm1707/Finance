namespace Finansije.Domain.Entiteti;

public class Transakcija
{
    public Guid Id { get; set; }
    public Guid KorisnikId { get; set; }
    public Guid KategorijaId { get; set; }

    public decimal Iznos { get; set; }              // u originalnoj valuti, npr. 80
    public string Valuta { get; set; } = "RSD";     // originalna valuta, npr. "EUR"
    public decimal KursRsd { get; set; }            // koliko RSD vredi 1 jedinica valute na dan transakcije
    public decimal IznosRsd { get; private set; }   // racuna baza: round(iznos * kurs_rsd, 2)

    public DateOnly Datum { get; set; }
    public string? Opis { get; set; }
    public DateTime Kreirana { get; set; }

    public Korisnik Korisnik { get; set; } = null!;
    public Kategorija Kategorija { get; set; } = null!;
}