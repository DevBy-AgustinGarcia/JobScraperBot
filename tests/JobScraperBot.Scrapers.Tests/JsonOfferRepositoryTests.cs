using JobScraperBot.Core.Models;
using JobScraperBot.Infrastructure.Persistence;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace JobScraperBot.Scrapers.Tests;

public sealed class JsonOfferRepositoryTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "jsb-repo-" + Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(_dir, "seen-offers.json");

    public JsonOfferRepositoryTests() => Directory.CreateDirectory(_dir);

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private JsonOfferRepository NewRepository() => new(FilePath, NullLogger<JsonOfferRepository>.Instance);

    [Fact]
    public void Load_CorruptFile_ThrowsInvalidDataExceptionNamingThePath()
    {
        File.WriteAllText(FilePath, "[{ \"SourceSite\": \"remoteok\", \"ExternalId\": ");

        var ex = Assert.Throws<InvalidDataException>(NewRepository);

        Assert.Contains(FilePath, ex.Message);
    }

    private static JobOffer Offer(string id) => new(
        SourceSite: "remoteok",
        ExternalId: id,
        Title: "Junior .NET Developer",
        Company: "Acme",
        Location: "Remote",
        IsRemote: true,
        Url: "https://example.com/" + id,
        PublishedAt: DateTime.UtcNow,
        Salary: null,
        RawDescription: "");

    [Fact]
    public async Task Save_ThenReloadWithNewInstance_KeepsKnownIds_AndLeavesOnlyTheTargetFile()
    {
        var repo = NewRepository();
        await repo.MarkSeenAsync([Offer("a"), Offer("b")], CancellationToken.None);

        await repo.SaveAsync(CancellationToken.None);

        var reloaded = await NewRepository().GetKnownActiveOrClosedIdsAsync("remoteok", CancellationToken.None);
        Assert.Equal(new HashSet<string> { "a", "b" }, reloaded);
        Assert.Equal([FilePath], Directory.GetFiles(_dir));
    }

    [Fact]
    public async Task Save_WhenItFails_KeepsPreviousFileIntact_AndLeavesNoTempFiles()
    {
        var repo = NewRepository();
        await repo.MarkSeenAsync([Offer("a")], CancellationToken.None);
        await repo.SaveAsync(CancellationToken.None);
        var before = await File.ReadAllTextAsync(FilePath);

        await repo.MarkSeenAsync([Offer("b")], CancellationToken.None);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repo.SaveAsync(cts.Token));

        Assert.Equal(before, await File.ReadAllTextAsync(FilePath));
        Assert.Equal([FilePath], Directory.GetFiles(_dir));
    }
}
