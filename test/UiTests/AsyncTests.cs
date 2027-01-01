using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests;

[Collection("Browser")]
public class AsyncTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task TableRecomputesParametersAndReportsFailure()
    {
        var dialogs = new List<string>();
        _page.Dialog += async (_, dialog) => { dialogs.Add(dialog.Message); await dialog.DismissAsync(); };
        await OpenAsync("/Async");
        var cell = _page.Locator("#people tbody td");
        await Expect(cell).ToHaveTextAsync("Ada");
        await _page.SelectOptionAsync("#region", "east");
        await Expect(cell).ToHaveTextAsync("Ben");
        await _page.RouteAsync("**/Async/People**", route => route.FulfillAsync(new() { Status = 503 }));
        await _page.SelectOptionAsync("#region", "west");
        await Expect(_page.Locator("#table-error")).ToHaveTextAsync("HTTP 503");
        Assert.Empty(dialogs);
        await _page.EvaluateAsync("() => { $('#people').DataTable().destroy(); }");
        await _page.SelectOptionAsync("#region", "east");
        Assert.False(await _page.EvaluateAsync<bool>("$.fn.dataTable.isDataTable('#people')"));
    }

    [Fact]
    public async Task ChartReloadsMappedArraysAndPreservesLastGoodData()
    {
        await OpenAsync("/Async");
        await _page.WaitForFunctionAsync("Chart.getChart('sales')?.data.labels[0] === 'May'");
        await _page.RouteAsync("**/Async/Series", route => route.FulfillAsync(new()
        {
            Json = new { report = new { months = new[] { "July" }, lines = new[] { new { data = new[] { 42 } } } } }
        }));
        await _page.ClickAsync("#reload");
        await _page.WaitForFunctionAsync("Chart.getChart('sales').data.labels[0] === 'July'");
        await _page.RouteAsync("**/Async/Series", route => route.FulfillAsync(new() { Json = new { } }));
        await _page.ClickAsync("#reload");
        await Expect(_page.Locator("#chart-error")).ToContainTextAsync("Expected labels");
        Assert.Equal(42, await _page.EvaluateAsync<int>("Chart.getChart('sales').data.datasets[0].data[0]"));
    }

    [Fact]
    public async Task OlderChartResponseCannotOverwriteTheNewerOne()
    {
        await OpenAsync("/Async");
        await _page.WaitForFunctionAsync("Chart.getChart('sales')?.data.labels[0] === 'May'");
        var result = await _page.EvaluateAsync<string>("""
            async () => {
                const chart = Chart.getChart('sales');
                let release, signal;
                const reply = month => ({ok: true, json: () => ({report: {months: [month], lines: [{data: [1]}]}})});
                window.fetch = (_, request) => new Promise(resolve => {
                    signal = request.signal;
                    release = () => resolve(reply('old'));
                });
                const slow = chart.reloadData();
                window.fetch = async () => reply('new');
                const updated = await chart.reloadData();
                release();
                return [signal.aborted, updated, await slow, chart.data.labels[0]].join(',');
            }
            """);
        Assert.Equal("true,true,false,new", result);
    }

    [Fact]
    public async Task InvalidConfirmationCanBeRetried()
    {
        await OpenAsync("/Async");
        await _page.ClickAsync("#confirm");
        await _page.FillAsync(".swal2-input", "no");
        await _page.ClickAsync(".swal2-confirm");
        await Expect(_page.Locator(".swal2-validation-message")).ToHaveTextAsync("Enter SAVE to confirm.");
        await _page.FillAsync(".swal2-input", "SAVE");
        await _page.ClickAsync(".swal2-confirm");
        await Expect(_page.Locator("#decision")).ToHaveTextAsync("Confirmed");
    }

    [Fact]
    public async Task TimedOutSearchReleasesLoadingStateAndAllowsRetry()
    {
        await OpenAsync("/Async");
        await _page.EvaluateAsync("""
            () => {
                const original = window.fetch;
                window.fetch = () => new Promise(() => {});
                document.querySelector('#items').tomselect.load('retry');
                window.restoreFetch = () => { window.fetch = original; };
            }
            """);
        await Expect(_page.Locator("#search-error")).ToContainTextAsync("timed out", new() { Timeout = 8000 });
        await _page.EvaluateAsync("() => { window.restoreFetch(); document.querySelector('#items').tomselect.load('retry'); }");
        await _page.WaitForFunctionAsync("document.querySelector('#items').tomselect.options.retry?.text === 'retry'");
        Assert.Equal(0, await _page.EvaluateAsync<int>("document.querySelector('#items').tomselect.loading"));
    }

    [Fact]
    public async Task SearchCancelsObsoleteRequestsAndCachesResults()
    {
        await OpenAsync("/Async");
        var result = await _page.EvaluateAsync<string>("""
            async () => {
                const control = document.querySelector('#items').tomselect;
                let count = 0, cancelled = false;
                const original = window.fetch;
                window.fetch = (url, options) => {
                    count++;
                    if (url.includes('q=slow')) return new Promise((resolve, reject) => {
                        options.signal.onabort = () => { cancelled = true; reject(Error('abort')); };
                    });
                    return original(url, options);
                };
                const load = query => new Promise(done => control.settings.load.call(control, query, done));
                const slow = load('slow');
                await Promise.resolve();
                const first = await load('fast');
                await slow;
                const cached = await load('fast');
                const hits = count;
                const now = Date.now;
                Date.now = () => now() + 31000;
                await load('fast');
                Date.now = now;
                return [cancelled, hits, count, first[0].text, cached[0].text].join(',');
            }
            """);
        Assert.Equal("true,2,3,fast,fast", result);
        await Expect(_page.Locator("#search-error")).ToBeEmptyAsync();
    }
}
