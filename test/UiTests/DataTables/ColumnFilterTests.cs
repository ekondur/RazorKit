using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.DataTables;

[Collection("Browser")]
public class ColumnFilterTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task RapidInputSendsOneRequestAndLeavesLocalTableUnchanged()
    {
        await OpenAsync("/DataTables/ColumnFilters");
        var names = _page.Locator("#remote tbody td:first-child");
        await Expect(names).ToHaveCountAsync(7);
        var requests = 0;
        _page.Request += (_, request) =>
        {
            if (request.Url.EndsWith("/CatalogRows")) Interlocked.Increment(ref requests);
        };
        await _page.Locator("#remoteExample .rk-column-filters input[type=text]").EvaluateAsync(
            @"input => {
                for (const value of ['D', 'De', 'Den']) {
                    input.value = value;
                    input.dispatchEvent(new Event('input'));
                }
            }");
        await Expect(names).ToHaveTextAsync(new[] { "Deniz" });
        Assert.Equal(1, requests);
        await Expect(_page.Locator("#local tbody tr")).ToHaveCountAsync(8);
    }

    [Theory]
    [InlineData("local", 8)]
    [InlineData("remote", 7)]
    public async Task CombineAndClearFilters(string id, int total)
    {
        await OpenAsync("/DataTables/ColumnFilters");
        var section = _page.Locator($"#{id}Example");
        var filters = section.Locator(".rk-column-filters");
        var names = section.Locator("tbody td:first-child");
        await Expect(names).ToHaveCountAsync(total);
        await filters.GetByLabel("Price from").FillAsync("15.50");
        await filters.GetByLabel("Price to").FillAsync("20.50");
        await Expect(names).ToHaveTextAsync(new[] { "Bursa", "Deniz", "İzmir" });
        await filters.GetByLabel("Listed to").FillAsync("2026-01-04");
        await Expect(names).ToHaveTextAsync(new[] { "Bursa", "Deniz" });
        await filters.GetByLabel("Name").FillAsync("Den");
        await Expect(names).ToHaveTextAsync(new[] { "Deniz" });
        await section.GetByText("Clear all filters").ClickAsync();
        await Expect(names).ToHaveCountAsync(total);

        await filters.GetByLabel("Available").SelectOptionAsync("true");
        await Expect(names).ToHaveCountAsync(5);
        await filters.GetByLabel("Shipping").SelectOptionAsync("1");
        await Expect(names).ToHaveTextAsync(new[] { "Bursa", "Deniz", "Fener" });
        await filters.GetByLabel("Stock").SelectOptionAsync(new[] { "7", "9" });
        await Expect(names).ToHaveTextAsync(new[] { "Bursa", "Deniz" });
        await section.Locator(".ts-control").ClickAsync();
        await section.Locator(".ts-dropdown [data-value='Office']").ClickAsync();
        await Expect(names).ToHaveTextAsync(new[] { "Deniz" });
        await section.GetByText("Clear all filters").ClickAsync();
        await Expect(names).ToHaveCountAsync(total);
        await Expect(section.Locator(".ts-control .item")).ToHaveCountAsync(0);
    }
}
