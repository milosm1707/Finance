using System.ComponentModel.DataAnnotations;

namespace Finansije.Application.Sefovi;

public record SefStatusDto(bool Postoji, DateTime? ZakljucanDo);

public record PostaviPinZahtev(
    [Required, RegularExpression(@"^\d{4,8}$", ErrorMessage = "PIN mora imati od 4 do 8 cifara.")] string Pin);

public record OtkljucajZahtev([Required] string Pin);

public record ResetujPinZahtev(
    [Required] string Lozinka,
    [Required, RegularExpression(@"^\d{4,8}$", ErrorMessage = "PIN mora imati od 4 do 8 cifara.")] string NoviPin);

public record SefTokenDto(string Token, DateTime Istice);