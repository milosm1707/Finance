using System.ComponentModel.DataAnnotations;
using Finansije.Domain;

namespace Finansije.Application.Kategorije;

public record KategorijaDto(
    Guid Id,
    string Naziv,
    TipKategorije Tip,
    string? Ikonica,
    string? Boja,
    bool Podrazumevana,
    bool Tajna,
    bool Arhivirana);

public record KategorijaZahtev(
    [Required, MaxLength(60)] string Naziv,
    [Required] TipKategorije? Tip,
    [MaxLength(50)] string? Ikonica,
    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Boja mora biti u formatu #RRGGBB.")] string? Boja,
    bool Tajna = false);