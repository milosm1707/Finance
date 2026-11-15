using Finansije.Application.Abstrakcije;
using Finansije.Infrastructure.Bezbednost;
using Finansije.Infrastructure.Kursevi;
using Finansije.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Finansije.Infrastructure.Kursevi;

namespace Finansije.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<FinansijeDbContext>(o => o
            .UseNpgsql(config.GetConnectionString("Default"))
            .UseSnakeCaseNamingConvention());
        services.AddScoped<IFinansijeDbContext>(sp => sp.GetRequiredService<FinansijeDbContext>());

        services.Configure<JwtPodesavanja>(config.GetSection(JwtPodesavanja.Sekcija));
        services.AddSingleton<IJwtGenerator, JwtGenerator>();
        services.AddSingleton<IHesiranjeLozinke, HesiranjeLozinke>();
        services.AddHttpClient<IKursnaLista, KursnaListaNbs>(c =>
        {
            c.BaseAddress = new Uri("https://kurs.resenje.org/");
            c.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}