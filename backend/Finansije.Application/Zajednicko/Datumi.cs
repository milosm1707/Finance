namespace Finansije.Application.Zajednicko;

public static class Datumi
{
    private static readonly TimeZoneInfo Beograd = TimeZoneInfo.FindSystemTimeZoneById("Europe/Belgrade");

    // "Danas" po srpskom vremenu, ne po UTC-u (izmedju ponoci i 1h bi UTC dao jucerasnji datum)
    public static DateOnly Danas =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Beograd));
}