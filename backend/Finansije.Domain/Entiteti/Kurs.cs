namespace Finansije.Domain.Entiteti;

// Srednji kurs NBS: koliko dinara vredi jedna jedinica valute na odredjeni dan
public class Kurs
{
    public DateOnly Datum { get; set; }
    public string Valuta { get; set; } = null!;
    public decimal RsdZaJedinicu { get; set; }
}