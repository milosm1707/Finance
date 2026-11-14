namespace Finansije.Application.Greske;

// Greska koju korisnik treba da vidi (pogresna lozinka, email zauzet...), sa HTTP statusom
public class PoslovnaGreska(string poruka, int statusKod = 400) : Exception(poruka)
{
    public int StatusKod { get; } = statusKod;
}