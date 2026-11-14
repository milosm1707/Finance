namespace Finansije.Domain.Entiteti;

public class Transakcija
{
    public Guid Id { get; set; }
    public Guid KorisnikId { get; set; }
    public Guid KategorijaId { get; set; }
    public decimal Iznos { get; set; }
    public DateOnly Datum { get; set; }
    public string? Opis { get; set; }
    public DateTime Kreirana { get; set; }

    public Korisnik Korisnik { get; set; } = null!;
    public Kategorija Kategorija { get; set; } = null!;
}