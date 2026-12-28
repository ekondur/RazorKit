using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests;

[Collection("Browser")]
public class Release23Tests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task HelpersRunWithTheirBrowserLibraries()
    {
        await OpenAsync("/Home/Release23");
        await _page.Locator("#people .dtcc-button_dropdown").ClickAsync(new() { Timeout = 5000 });
        await _page.Locator(".dtcc-button_orderDesc").ClickAsync();
        await Expect(_page.Locator("#people tbody td").First).ToHaveTextAsync("Ben");
        Assert.Equal(0.5, await _page.EvaluateAsync<double>("Chart.getChart('trend').scales.y.min"));
        await _page.Locator("#save").ClickAsync();
        await Expect(_page.Locator(".swal2-confirm")).ToHaveTextAsync("Yes");
        await _page.Locator(".swal2-confirm").ClickAsync();
        await Expect(_page.Locator("#result")).ToHaveTextAsync("Saved");
        await _page.Locator("#products-ts-control").FillAsync("Product");
        await Expect(_page.Locator(".option[data-value='1']")).ToBeVisibleAsync();
        await _page.Locator(".ts-dropdown-content").EvaluateAsync("el => el.scrollTop = el.scrollHeight");
        await Expect(_page.Locator(".option[data-value='21']")).ToHaveCountAsync(1);
    }
}
