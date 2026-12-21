using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.ChartJs;

[Collection("Browser")]
public class ChartTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task HomeLinksToEveryLibraryAndChartExample()
    {
        await _page.GotoAsync(Fixture.BaseUrl);
        foreach (var path in new[] { "/Home/DataTables", "/ChartJs", "/Home/SweetAlert2", "/TomSelect" })
            Assert.True(await _page.Locator($"main a[href='{path}']").CountAsync() > 0, path);
        await _page.Locator("main a[href='/ChartJs']").ClickAsync();
        await Expect(_page.Locator("main li a")).ToHaveCountAsync(10);
    }

    [Theory]
    [InlineData("Line")]
    [InlineData("Bar")]
    [InlineData("Bubble")]
    [InlineData("Doughnut")]
    [InlineData("Pie")]
    [InlineData("Mixed")]
    [InlineData("PolarArea")]
    [InlineData("Radar")]
    [InlineData("Scatter")]
    [InlineData("Animation")]
    public async Task MigratedChartsRender(string action)
    {
        var response = await _page.GotoAsync(Fixture.BaseUrl + "/ChartJs/" + action);
        Assert.True(response?.Ok);
        await _page.WaitForFunctionAsync("() => typeof Chart !== 'undefined' && !!Chart.getChart('canvasId')");
        await Expect(_page.Locator("#canvasId")).ToBeVisibleAsync();
    }
}
