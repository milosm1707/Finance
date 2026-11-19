using Finansije.Application.Abstrakcije;

namespace Finansije.Api.Bezbednost;

// Cita sef token iz zaglavlja X-Sef-Token i proverava ga (jednom po zahtevu)
public class SefKontekst(IHttpContextAccessor http, ITrenutniKorisnik trenutni, IJwtGenerator jwt) : ISefKontekst
{
    public const string Zaglavlje = "X-Sef-Token";
    private bool? _otkljucan;

    public async Task<bool> JeOtkljucanAsync()
    {
        if (_otkljucan is { } poznato) return poznato;

        var token = http.HttpContext?.Request.Headers[Zaglavlje].ToString();
        _otkljucan = !string.IsNullOrEmpty(token) && await jwt.ProveriSefTokenAsync(token, trenutni.Id);
        return _otkljucan.Value;
    }
}