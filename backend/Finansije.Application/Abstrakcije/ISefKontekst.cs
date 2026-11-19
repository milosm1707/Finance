namespace Finansije.Application.Abstrakcije;

// Da li trenutni zahtev nosi vazeci sef token ulogovanog korisnika
public interface ISefKontekst
{
    Task<bool> JeOtkljucanAsync();
}