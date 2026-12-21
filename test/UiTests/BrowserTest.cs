using Microsoft.Playwright;
using Xunit;

namespace RazorKit.UiTests;

[CollectionDefinition("Browser")]
public sealed class BrowserCollection : ICollectionFixture<BrowserFixture> { }

public abstract class BrowserTest(BrowserFixture fixture) : IAsyncLifetime
{
    protected BrowserFixture Fixture { get; } = fixture;
    protected string ArtifactDirectory => Path.Combine(Fixture.Root, "artifacts", "playwright", Fixture.Browser.BrowserType.Name);
    private IBrowserContext _context = null!;
    protected IPage _page = null!;
    private readonly List<string> _errors = [];

    public virtual async Task InitializeAsync()
    {
        Directory.CreateDirectory(ArtifactDirectory);
        _context = await Fixture.Browser.NewContextAsync(new()
        {
            // DataTables passes the browser locale to localeCompare when sorting non-ASCII names.
            Locale = "en-US",
            ViewportSize = new() { Width = 1280, Height = 900 }
        });
        _context.SetDefaultTimeout(10000);
        var origin = new Uri(Fixture.BaseUrl).GetLeftPart(UriPartial.Authority);
        await _context.RouteAsync("**/*", route =>
        {
            var url = route.Request.Url;
            if (new Uri(url).GetLeftPart(UriPartial.Authority) == origin)
                return route.ContinueAsync();

            _errors.Add($"Unexpected external request to {url}");
            return route.AbortAsync();
        });
        await _context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
        _page = await _context.NewPageAsync();
        _page.PageError += (_, error) => _errors.Add(error);
    }

    protected async Task OpenAsync(string path)
    {
        var response = await _page.GotoAsync(Fixture.BaseUrl + path);
        Assert.True(response?.Ok, $"GET {path} returned {response?.Status}");
    }

    public async Task DisposeAsync()
    {
        if (_context == null) return;
        try
        {
            var trace = Path.Combine(ArtifactDirectory, $"{GetType().Name}-{Guid.NewGuid()}.zip");
            await _context.Tracing.StopAsync(new() { Path = trace });
        }
        finally
        {
            await _context.CloseAsync();
        }
        Assert.Empty(_errors);
    }
}
