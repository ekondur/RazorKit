using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.DataTables;

[Collection("Browser")]
public class ServerSideTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    private ILocator Names => _page.Locator("#products tbody tr td:nth-child(2)");
    private ILocator Search => _page.Locator(".dt-search input");
    private ILocator Heading(string name) => _page.Locator(".dt-scroll-head th").GetByText(name, new() { Exact = true });

    private async Task OpenProductsAsync()
    {
        await OpenAsync("/DataTables/ServerSide");
        await Expect(Names).ToHaveTextAsync(new[] { "Atlas", "Bursa", "Ceviz" });
    }

    [Fact]
    public async Task SortsByAliasedNameInBothDirections()
    {
        await OpenProductsAsync();
        await Heading("Name").ClickAsync();
        await Expect(_page.Locator(".dt-scroll-head th[aria-sort=ascending]")).ToHaveTextAsync("Name");
        await Heading("Name").ClickAsync();
        await Expect(_page.Locator(".dt-scroll-head th[aria-sort=descending]")).ToHaveTextAsync("Name");
        await Expect(Names).Not.ToContainTextAsync(new[] { "Atlas" });
        await Heading("Price").ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "Atlas", "Ceviz", "Bursa" });
        await Heading("Price").ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "Şile", "Fener", "Ege" });
    }

    [Fact]
    public async Task ShiftClickOrdersTiesByASecondColumn()
    {
        await OpenProductsAsync();
        await Heading("Stock").ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "Şile", "Ege", "Ceviz" });
        await Heading("Stock").ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "İzmir", "Bursa", "Deniz" });
        var shift = new LocatorClickOptions { Modifiers = new[] { KeyboardModifier.Shift } };
        await _page.RunAndWaitForResponseAsync(() => Heading("Price").ClickAsync(shift), "**/DataTables/Rows");
        await Heading("Price").ClickAsync(shift);
        await Expect(Names).ToHaveTextAsync(new[] { "İzmir", "Deniz", "Bursa" });
    }

    [Fact]
    public async Task NavigatesPagesAndRespectsTheLastPartialPage()
    {
        await OpenProductsAsync();
        await _page.Locator(".dt-paging .next").ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "Deniz", "Ege", "Fener" });
        await _page.Locator(".dt-paging .last").ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "İzmir", "Şile" });
        await Expect(_page.Locator(".dt-paging .next")).ToHaveAttributeAsync("aria-disabled", "true");
        await _page.Locator(".dt-paging .first").ClickAsync();
        await Expect(Names.First).ToHaveTextAsync("Atlas");
    }

    [Fact]
    public async Task ChangesPageLengthAndCanShowAllMatches()
    {
        await OpenProductsAsync();
        var length = _page.Locator(".dt-length select");
        await length.SelectOptionAsync("5");
        await Expect(Names).ToHaveCountAsync(5);
        await length.SelectOptionAsync("-1");
        await Expect(Names).ToHaveCountAsync(8);
        await Expect(Names.Last).ToHaveTextAsync("Şile");
    }

    [Fact]
    public async Task SearchHandlesNullCellsNoMatchesAndClearing()
    {
        await OpenProductsAsync();
        await Expect(_page.Locator("#products tbody tr").Last).ToContainTextAsync("Unassigned");
        await Search.FillAsync("Office");
        await Search.PressAsync("Enter");
        await Expect(Names).ToHaveTextAsync(new[] { "Atlas", "Deniz", "Fener" });
        await Search.FillAsync("absent-product");
        await Search.PressAsync("Enter");
        await Expect(_page.Locator("#products .dt-empty")).ToHaveTextAsync("No matching records found");
        await Search.ClearAsync();
        await Search.PressAsync("Enter");
        await Expect(Names).ToHaveTextAsync(new[] { "Atlas", "Bursa", "Ceviz" });
    }

    [Fact]
    public async Task AjaxFailureShowsRetryAndRecoversWithRealServerData()
    {
        await _page.RouteAsync("**/DataTables/Rows",
            route => route.FulfillAsync(new() { Status = 503, Body = "Unavailable" }), new() { Times = 1 });
        await OpenAsync("/DataTables/ServerSide");
        await Expect(_page.GetByRole(AriaRole.Alert)).ToContainTextAsync("Products could not be loaded");
        await _page.GetByRole(AriaRole.Button, new() { Name = "Retry" }).ClickAsync();
        await Expect(Names).ToHaveTextAsync(new[] { "Atlas", "Bursa", "Ceviz" });
        await Expect(_page.Locator("#load-error")).ToBeHiddenAsync();
    }

    [Theory]
    [InlineData(390, 844)]
    [InlineData(1280, 900)]
    public async Task SearchAndTableFitTheViewport(int width, int height)
    {
        await _page.SetViewportSizeAsync(width, height);
        await OpenProductsAsync();
        await Expect(Search).ToBeInViewportAsync();
        await Expect(_page.Locator("#products tbody tr").First.Locator("td").Last)
            .ToBeInViewportAsync(new() { Ratio = 0.95f });
        Assert.True(await _page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= window.innerWidth"));
        await _page.ScreenshotAsync(new() {
            Path = Path.Combine(ArtifactDirectory, $"products-{width}.png"), FullPage = true
        });
        await Search.FillAsync("Şile");
        await Search.PressAsync("Enter");
        await Expect(Names).ToHaveTextAsync(new[] { "Şile" });
    }
}
