using Finansije.Application.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace Finansije.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthServis>();
        return services;
    }
}