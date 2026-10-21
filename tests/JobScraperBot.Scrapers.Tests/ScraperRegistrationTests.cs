using JobScraperBot.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace JobScraperBot.Scrapers.Tests;

public class ScraperRegistrationTests
{
    [Fact]
    public void AddJobScrapers_ResolvesEachScraperExactlyOnce()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddJobScrapers();
        using var provider = services.BuildServiceProvider();

        var scrapers = provider.GetServices<IJobScraper>().ToList();

        var duplicated = scrapers
            .GroupBy(s => s.GetType().Name)
            .Where(g => g.Count() > 1)
            .Select(g => $"{g.Key} x{g.Count()}")
            .ToList();

        Assert.True(duplicated.Count == 0, "Registrados más de una vez: " + string.Join(", ", duplicated));
        Assert.Equal(6, scrapers.Count);
    }
}
