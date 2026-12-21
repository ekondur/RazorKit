using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.SweetAlert2;

[Collection("Browser")]
public class SweetAlertTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    [Fact]
    public async Task MigratedSweetAlertExampleOpensAndCloses()
    {
        await OpenAsync("/Home/SweetAlert2");
        await _page.Locator("#run-alert").ClickAsync();
        await Expect(_page.Locator(".swal2-title")).ToHaveTextAsync("Export complete");
        await _page.Locator(".swal2-confirm").ClickAsync();
        await Expect(_page.Locator(".swal2-popup")).ToHaveCountAsync(0);
        await Expect(_page.Locator("#result-alert")).ToHaveTextAsync("Export acknowledged.");
    }
}
