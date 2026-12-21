using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.DataTables;

[Collection("Browser")]
public class ColumnAndCommandTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task VisibilityMenuHidesAndRestoresPriceCells()
    {
        await OpenAsync("/DataTables/Extensions");
        var header = _page.Locator("#columns thead th");
        var first = _page.Locator("#columns tbody tr").First.Locator("td");
        await _page.Locator(".buttons-colvis").ClickAsync();
        var price = _page.Locator(".dt-button-collection").GetByText("Price", new() { Exact = true });
        await price.ClickAsync();
        await Expect(header).ToHaveTextAsync(new[] { "Id", "Name", "Stock" });
        await Expect(first).ToHaveTextAsync(new[] { "1", "Atlas", "5" });
        await price.ClickAsync();
        await Expect(header).ToHaveTextAsync(new[] { "Id", "Name", "Price", "Stock" });
        await Expect(first).ToHaveTextAsync(new[] { "1", "Atlas", "10.5", "5" });
    }

    [Fact]
    public async Task DraggingAHeaderMovesItsData()
    {
        await OpenAsync("/DataTables/Extensions");
        var headers = _page.Locator("#columns thead th");
        await Expect(headers).ToHaveTextAsync(new[] { "Id", "Name", "Price", "Stock" });
        var source = (await headers.Last.BoundingBoxAsync())!;
        var target = (await headers.First.BoundingBoxAsync())!;
        await _page.Mouse.MoveAsync(source.X + source.Width / 2, source.Y + source.Height / 2);
        await _page.Mouse.DownAsync();
        await _page.Mouse.MoveAsync(target.X + 3, target.Y + target.Height / 2, new() { Steps = 20 });
        await _page.Mouse.UpAsync();
        await Expect(headers).ToHaveTextAsync(new[] { "Stock", "Id", "Name", "Price" });
        await Expect(_page.Locator("#columns tbody tr").First.Locator("td"))
            .ToHaveTextAsync(new[] { "5", "1", "Atlas", "10.5" });
    }

    [Fact]
    public async Task InspectReadsTheSelectedRowAfterFiltering()
    {
        await OpenAsync("/DataTables/Commands");
        await _page.Locator(".dt-search input").FillAsync("Bursa");
        await Expect(_page.Locator("#commands tbody tr")).ToHaveCountAsync(1);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Inspect" }).ClickAsync();
        await Expect(_page.Locator("#command-result")).ToHaveTextAsync("Bursa • Stock 7");
    }

    [Fact]
    public async Task GroupMenuInvokesItsAction()
    {
        await OpenAsync("/DataTables/Commands");
        var row = _page.Locator("#commands tbody tr").Filter(new() { HasText = "Atlas" });
        await row.GetByRole(AriaRole.Button, new() { Name = "Reports" }).ClickAsync();
        await row.GetByRole(AriaRole.Link, new() { Name = "Stock report" }).ClickAsync();
        await Expect(_page.Locator("#command-result")).ToHaveTextAsync("Stock report selected");
        await Expect(row.Locator(".dropdown-menu")).ToBeHiddenAsync();
    }
}
