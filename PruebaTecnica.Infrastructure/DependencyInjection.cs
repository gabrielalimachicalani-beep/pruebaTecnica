using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Infrastructure.ExternalServices;
using PruebaTecnica.Infrastructure.Persistence;
using PruebaTecnica.Infrastructure.Repositories;

namespace PruebaTecnica.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string hexaRateBaseUrl = "https://hexarate.paikama.co/")
    {
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));
        services.AddScoped<IIngresoRepository, IngresoRepository>();

        services.AddHttpClient<ITipoCambioProvider, HexaRateTipoCambioProvider>(client =>
        {
            client.BaseAddress = new Uri(hexaRateBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}