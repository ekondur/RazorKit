using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace RazorKit.UiTests.DataTables;

[Collection("Browser")]
public class ExportTests(BrowserFixture fixture) : BrowserTest(fixture)
{
    private async Task<string> DownloadAsync(string label, string extension)
    {
        var button = _page.GetByRole(AriaRole.Button, new() { Name = label, Exact = true });
        var download = await _page.RunAndWaitForDownloadAsync(() => button.ClickAsync());
        Assert.Equal(extension, Path.GetExtension(download.SuggestedFilename));
        var path = Path.Combine(ArtifactDirectory, $"products{extension}");
        await download.SaveAsAsync(path);
        return path;
    }

    [Fact]
    public async Task CsvIncludesUtf8RowsBeyondTheVisiblePage()
    {
        await OpenAsync("/DataTables/Export");
        await Expect(_page.Locator("#exports tbody tr")).ToHaveCountAsync(3);
        var path = await DownloadAsync("CSV", ".csv");
        // Buttons can append an empty footer line. Preserve any blank rows inside the data.
        var csv = await File.ReadAllTextAsync(path, Encoding.UTF8);
        var lines = csv.TrimEnd('\r', '\n').ReplaceLineEndings("\n").Split('\n');
        Assert.Equal(9, lines.Length);
        Assert.Equal("\"Id\",\"Name\",\"Price\"", lines[0]);
        Assert.Equal("\"8\",\"Şile\",\"41\"", lines.Last());
    }

    [Fact]
    public async Task ExcelOnlyContainsFilteredProducts()
    {
        await OpenAsync("/DataTables/Export");
        await _page.Locator(".dt-search input").FillAsync("Bursa");
        await Expect(_page.Locator("#exports tbody tr")).ToHaveCountAsync(1);
        var path = await DownloadAsync("Excel", ".xlsx");
        using var workbook = ZipFile.OpenRead(path);
        using var sheet = workbook.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var rows = XDocument.Load(sheet).Descendants(ns + "row").ToArray();
        var product = Assert.Single(rows, row => row.Value.Contains("Bursa"));
        Assert.Equal(new[] { "2", "Bursa", "15.5" }, product.Elements(ns + "c").Select(cell => cell.Value));
        Assert.DoesNotContain(rows, row => row.Value.Contains("Atlas"));
    }

    [Fact]
    public async Task PdfDownloadHasAPageAndTrailer()
    {
        await OpenAsync("/DataTables/Export");
        var path = await DownloadAsync("PDF", ".pdf");
        var pdf = Encoding.Latin1.GetString(await File.ReadAllBytesAsync(path));
        Assert.StartsWith("%PDF-", pdf);
        Assert.Matches(@"/Type\s*/Page\b", pdf);
        Assert.EndsWith("%%EOF", pdf.TrimEnd());
    }
}
