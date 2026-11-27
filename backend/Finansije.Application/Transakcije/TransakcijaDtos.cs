using System.ComponentModel.DataAnnotations;
using Finansije.Domain;

namespace Finansije.Application.Transakcije;

public record TransakcijaDto(
    Guid Id,
    Guid KategorijaId,
    string KategorijaNaziv,
    TipKategorije Tip,
    string? Ikonica,
    string? Boja,
    decimal Iznos,
    string Valuta,
    decimal KursRsd,
    decimal IznosRsd,
    DateOnly Datum,
    string? Opis);

public record TransakcijaZahtev(
    [Required] Guid? KategorijaId,
    [Range(typeof(decimal), "0.01", "99999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Iznos mora biti između 0,01 i 99.999.999,99.")] decimal Iznos,
    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Valuta mora biti troslovni kod, npr. EUR.")] string Valuta,
    [Required] DateOnly? Datum,
    [MaxLength(500)] string? Opis);

public class TransakcijaFilter
{
    public DateOnly? Od { get; set; }
    public DateOnly? Do { get; set; }
    public Guid? KategorijaId { get; set; }
    public TipKategorije? Tip { get; set; }
    public string? Pretraga { get; set; }
    public int Stranica { get; set; } = 1;
    public int Velicina { get; set; } = 20;
    public bool SamoTajne { get; set; }
}

public record StranicaTransakcija(
    List<TransakcijaDto> Stavke,
    int Ukupno,
    int Stranica,
    int Velicina,
    decimal UkupnoRashodRsd,
    decimal UkupnoPrihodRsd);