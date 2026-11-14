namespace Finansije.Domain.Entiteti;

// Podrazumevana kategorija koju je korisnik sakrio za sebe
public class SkrivenaKategorija
{
    public Guid KorisnikId { get; set; }
    public Guid KategorijaId { get; set; }

    public Korisnik Korisnik { get; set; } = null!;
    public Kategorija Kategorija { get; set; } = null!;
}