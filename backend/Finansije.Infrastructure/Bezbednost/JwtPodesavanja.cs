namespace Finansije.Infrastructure.Bezbednost;

public class JwtPodesavanja
{
    public const string Sekcija = "Jwt";

    public string Kljuc { get; set; } = "";
    public string Izdavac { get; set; } = "";
    public string Publika { get; set; } = "";
    public int TrajanjeMinuta { get; set; } = 60;
    public int SefTrajanjeMinuta { get; set; } = 15;
}