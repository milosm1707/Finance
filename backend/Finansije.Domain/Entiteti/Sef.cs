namespace Finansije.Domain.Entiteti;

public class Sef
{
    public Guid KorisnikId { get; set; }    // jedan sef po korisniku
    public string PinHash { get; set; } = null!;
    public int NeuspeliPokusaji { get; set; }
    public DateTime? ZakljucanDo { get; set; }

    public Korisnik Korisnik { get; set; } = null!;
}