using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.DataTables;

[Collection("Browser")]
public class FilteringTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task DecimalRangeExcludesBothBoundariesAndCombinesWithSearch()
    {
        await OpenAsync("/DataTables/Filtering");
        var names = _page.Locator("#filtered tbody td:nth-child(2)");
        await Expect(names).ToHaveTextAsync(new[] { "Bursa", "Ceviz", "İzmir" });
        await Expect(_page.Locator(".dt-info")).ToContainTextAsync("filtered from 8 total entries");
        var search = _page.Locator(".dt-search input");
        await search.FillAsync("Ceviz");
        await search.PressAsync("Enter");
        await Expect(names).ToHaveTextAsync(new[] { "Ceviz" });
        await search.FillAsync("Atlas");
        await search.PressAsync("Enter");
        await Expect(_page.Locator("#filtered .dt-empty")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task TurkishCharactersAndPagingLabelsRoundTrip()
    {
        await OpenAsync("/DataTables/Localization");
        var names = _page.Locator("#turkish tbody td:nth-child(2)");
        await Expect(names).ToHaveCountAsync(8);
        await Expect(_page.Locator(".dt-paging .next")).ToHaveTextAsync("Sonraki");
        var search = _page.GetByLabel("Ara", new() { Exact = true });
        foreach (var product in new[] { "İzmir", "Şile" })
        {
            await search.FillAsync(product);
            await search.PressAsync("Enter");
            await Expect(names).ToHaveTextAsync(new[] { product });
        }
        await search.FillAsync("bulunmayan");
        await search.PressAsync("Enter");
        await Expect(_page.Locator("#turkish .dt-empty")).ToHaveTextAsync("Eşleşen kayıt bulunamadı");
    }
}
