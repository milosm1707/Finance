using Finansije.Domain;
using Finansije.Domain.Entiteti;

namespace Finansije.Infrastructure.Persistence.Seed;

public static class PodrazumevaneKategorije
{
    // Fiksni ID-jevi: seed podaci moraju imati isti ID pri svakoj migraciji
    private static Kategorija K(int broj, string naziv, TipKategorije tip, string ikonica, string boja) => new()
    {
        Id = Guid.Parse($"00000000-0000-0000-0000-{broj:D12}"),
        Naziv = naziv,
        Tip = tip,
        Ikonica = ikonica,
        Boja = boja
    };

    public static readonly Kategorija[] Sve =
    [
        // Rashodi
        K(1,  "Namirnice",         TipKategorije.Rashod, "shopping_cart",      "#E57373"),
        K(2,  "Stanovanje",        TipKategorije.Rashod, "home",            "#64B5F6"),
        K(3,  "Režije",            TipKategorije.Rashod, "bolt",            "#FFB74D"),
        K(4,  "Prevoz",            TipKategorije.Rashod, "directions_bus",  "#4DB6AC"),
        K(5,  "Zdravlje",          TipKategorije.Rashod, "local_hospital",  "#F06292"),
        K(6,  "Odeća i obuća",     TipKategorije.Rashod, "checkroom",       "#BA68C8"),
        K(7,  "Zabava i izlasci",  TipKategorije.Rashod, "celebration",     "#FF8A65"),
        K(8,  "Obrazovanje",       TipKategorije.Rashod, "school",          "#7986CB"),
        K(9,  "Pretplate",         TipKategorije.Rashod, "subscriptions",   "#A1887F"),
        K(10, "Pokloni",           TipKategorije.Rashod, "redeem",          "#F48FB1"),
        K(11, "Ostali rashodi",    TipKategorije.Rashod, "more_horiz",      "#90A4AE"),

        // Prihodi
        K(101, "Plata",            TipKategorije.Prihod, "payments",        "#81C784"),
        K(102, "Stipendija",       TipKategorije.Prihod, "workspace_premium","#AED581"),
        K(103, "Honorari",         TipKategorije.Prihod, "work",            "#4DD0E1"),
        K(104, "Primljeni pokloni",TipKategorije.Prihod, "card_giftcard",   "#FFD54F"),
        K(105, "Ostali prihodi",   TipKategorije.Prihod, "attach_money",    "#A5D6A7"),
    ];
}