using JobScraperBot.Core.Interfaces;
using JobScraperBot.Scrapers.Utn;
using Microsoft.Extensions.DependencyInjection;

namespace JobScraperBot.Scrapers;

public static class ScraperServiceCollectionExtensions
{
    // Para agregar un sitio nuevo: crear la clase IJobScraper en JobScraperBot.Scrapers
    // y agregar una línea acá. Nada más del sistema necesita cambiar.
    public static IServiceCollection AddJobScrapers(this IServiceCollection services)
    {
        services.AddHttpClient<RemotiveScraper>();
        services.AddSingleton<IJobScraper, RemotiveScraper>();

        services.AddHttpClient<UtnBusquedasLaboralesScraper>();
        services.AddSingleton<IJobScraper, UtnBusquedasLaboralesScraper>();

        services.AddHttpClient<UtnPasantiasScraper>();
        services.AddSingleton<IJobScraper, UtnPasantiasScraper>();

        services.AddHttpClient<RemoteOkScraper>();
        services.AddSingleton<IJobScraper, RemoteOkScraper>();

        services.AddHttpClient<WeRemotoScraper>();
        services.AddSingleton<IJobScraper, WeRemotoScraper>();

        services.AddHttpClient<GetOnBoardScraper>();
        services.AddSingleton<IJobScraper, GetOnBoardScraper>();

        return services;
    }
}
