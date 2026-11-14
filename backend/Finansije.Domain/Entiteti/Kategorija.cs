namespace Finansije.Domain.Entiteti;

public class Kategorija
{
    public Guid Id { get; set; }
    public Guid? KorisnikId { get; set; }   // null = podrazumevana (sistemska) kategorija
    public string Naziv { get; set; } = null!;
    public TipKategorije Tip { get; set; }
    public string? Ikonica { get; set; }
    public string? Boja { get; set; }       // npr. "#4CAF50"
    public bool Tajna { get; set; }
    public bool Arhivirana { get; set; }

    public Korisnik? Korisnik { get; set; }
    public ICollection<Transakcija> Transakcije { get; set; } = [];
}