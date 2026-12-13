namespace Finansije.Application.Izvestaji;

public record KategorijaZbirDto(Guid KategorijaId, string Naziv, string? Boja, string? Ikonica, decimal IznosRsd);

public record MesecZbirDto(int Godina, int Mesec, decimal RashodRsd, decimal PrihodRsd);

public record PregledDto(
    int Godina,
    int Mesec,
    decimal RashodRsd,
    decimal PrihodRsd,
    decimal RashodPrethodniRsd,
    int BrojTransakcija,
    List<KategorijaZbirDto> RashodiPoKategorijama,
    List<MesecZbirDto> PoslednjiMeseci);