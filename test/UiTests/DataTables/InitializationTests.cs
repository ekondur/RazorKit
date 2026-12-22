using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.DataTables;

[Collection("Browser")]
public class InitializationTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task MigratedDataTableLoadsAndSearchesServerData()
    {
        await OpenAsync("/Home/DataTables");
        await Expect(_page.Locator("#DataTableId tbody")).ToContainTextAsync("Jon Snow");
        await Expect(_page.Locator("#DataTableId tbody")).ToContainTextAsync("Arya Stark");
        var search = _page.Locator(".dt-search input");
        await search.FillAsync("Arya");
        await search.PressAsync("Enter");
        await Expect(_page.Locator("#DataTableId tbody")).ToContainTextAsync("Arya Stark");
        await Expect(_page.Locator("#DataTableId tbody")).Not.ToContainTextAsync("Jon Snow");
    }

    [Fact]
    public async Task CatalogLinksToAllDataTablesExamples()
    {
        await OpenAsync("/Home/DataTables");
        await _page.GetByRole(AriaRole.Link, new() { Name = "Explore DataTables examples" }).ClickAsync();
        var links = _page.Locator("main li a");
        await Expect(links).ToHaveCountAsync(8);
        foreach (var path in new[] { "ServerSide", "LocalData", "Filtering", "ColumnFilters", "Commands", "Export", "Extensions", "Localization" })
            await Expect(_page.Locator($"main a[href='/DataTables/{path}']")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task LocalTablesHaveIndependentSearchAndDoNotFetchRows()
    {
        var requests = new List<string>();
        _page.Request += (_, request) =>
        {
            if (request.ResourceType is "xhr" or "fetch") requests.Add(request.Url);
        };

        await OpenAsync("/DataTables/LocalData");
        var catalog = _page.Locator("#catalog tbody tr");
        var inventory = _page.Locator("#inventory tbody tr");
        await Expect(catalog).ToHaveCountAsync(8);
        await Expect(inventory).ToHaveCountAsync(8);
        await Expect(catalog.Locator("td:first-child")).ToHaveTextAsync(
            new[] { "Atlas", "Bursa", "Ceviz", "Deniz", "Ege", "Fener", "İzmir", "Şile" });
        await Expect(_page.Locator("#unavailable .dt-empty")).ToHaveTextAsync("All products are in stock");
        await _page.Locator("#catalog_wrapper .dt-search input").FillAsync("Ceviz");
        await Expect(catalog).ToHaveCountAsync(1);
        await Expect(catalog.Locator("td")).ToHaveTextAsync(new[] { "Ceviz", "Unassigned" });
        await Expect(inventory).ToHaveCountAsync(8);
        await _page.Locator("#inventory_wrapper .dt-search input").FillAsync("Atlas");
        await Expect(inventory).ToHaveCountAsync(1);
        await Expect(inventory.Locator("td")).ToHaveTextAsync(new[] { "Atlas", "5" });
        await Expect(catalog).ToContainTextAsync("Ceviz");
        Assert.Empty(requests);
    }
}
