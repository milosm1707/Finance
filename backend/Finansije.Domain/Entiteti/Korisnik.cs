namespace Finansije.Domain.Entiteti;

public class Korisnik
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string LozinkaHash { get; set; } = null!;
    public string Ime { get; set; } = null!;
    public string Valuta { get; set; } = "RSD";
    public UlogaKorisnika Uloga { get; set; } = UlogaKorisnika.Korisnik;
    public DateTime Kreiran { get; set; }

    public ICollection<Kategorija> Kategorije { get; set; } = [];
    public ICollection<Transakcija> Transakcije { get; set; } = [];
    public Sef? Sef { get; set; }
}