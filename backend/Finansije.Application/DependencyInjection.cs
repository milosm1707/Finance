using Finansije.Application.Auth;
using Finansije.Application.Kategorije;
using Finansije.Application.Sefovi;
using Finansije.Application.Transakcije;
using Microsoft.Extensions.DependencyInjection;

namespace Finansije.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthServis>();
        services.AddScoped<KategorijaServis>();
        services.AddScoped<TransakcijaServis>();
        services.AddScoped<SefServis>();
        return services;
    }
}