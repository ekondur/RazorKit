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

    [Fact]
    public async Task HorizontalBarsRespondToPointerAndUseConfiguredTooltipColors()
    {
        await OpenAsync("/ChartJs/Bar");
        var canvas = _page.Locator("#canvasId");
        await Expect(canvas).ToBeVisibleAsync();
        var point = await canvas.EvaluateAsync<float[]>(@"el => {
            const chart = Chart.getChart(el);
            chart.stop();
            chart.update('none');
            const bar = chart.getDatasetMeta(0).data[0];
            const point = bar.getCenterPoint();
            return [point.x, point.y, Number(bar.horizontal)];
        }");
        Assert.Equal(1f, point[2]);
        await canvas.HoverAsync(new() { Position = new() { X = point[0], Y = point[1] } });
        await _page.WaitForFunctionAsync("() => Chart.getChart('canvasId').tooltip.dataPoints?.[0]?.label === 'January'");
        var settings = await canvas.EvaluateAsync<string[]>(@"el => {
            const chart = Chart.getChart(el);
            const tooltip = chart.options.plugins.tooltip;
            const ticks = chart.scales.x.options.ticks;
            return [Chart.version, chart.scales.x.type, chart.scales.y.type, chart.options.interaction.mode, ticks.align, ticks.crossAlign,
                    tooltip.backgroundColor, tooltip.borderColor];
        }");
        Assert.Equal(new[] { "4.6.4", "linear", "category", "index", "inner", "far", "#243450", "#88bbef" }, settings);
    }

    [Theory]
    [InlineData("Pie", 3)]
    [InlineData("Doughnut", 3)]
    [InlineData("PolarArea", 5)]
    public async Task ArcLegendsListEachCategory(string action, int count)
    {
        await OpenAsync("/ChartJs/" + action);
        var labels = await _page.EvaluateAsync<string[]>(
            "() => Chart.getChart('canvasId').legend.legendItems.map(item => item.text)");
        Assert.Equal(count, labels.Length);
        Assert.Equal("Red", labels[0]);
    }
}
