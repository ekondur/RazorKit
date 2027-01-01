using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RazorKit.DataTables.Builders;
using RazorKit.DataTables.Data;
using Xunit;

namespace RazorKit.DataTables.UnitTests;

public class RenderingTests
{
    [Fact]
    public void RequestOptionsKeepExistingDataCallbackAndEscapeNames()
    {
        var table = Table().DataSource(d => d.URL("/api").Data("extra").Parameter("a</script>", "getRegion")
            .Timeout(1000).CancelPrevious().OnError("app.failed"));
        var js = table.RenderScript().ToString();
        Assert.Equal(js, table.RenderScript().ToString());
        Assert.Contains("d.data = extra();", js);
        Assert.Contains("getRegion(d)", js);
        Assert.Contains("previous.abort()", js);
        Assert.DoesNotContain("a</script>", js);
        Assert.Contains("app.failed", js);
        Assert.Throws<ArgumentException>(() => Table().DataSource(d => d.OnError("bad()")));
        Assert.Throws<ArgumentOutOfRangeException>(() => Table().DataSource(d => d.Timeout(0)));
    }

    private class Row
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime Created { get; set; }
    }

    private static DatatableBuilder<Row> Table() => RKHelperExtensions.DataTable<Row>(null)
        .Columns(columns => columns.Field(row => row.Name));

    private static JObject Options(DatatableBuilder<Row> table)
    {
        var script = table.RenderScript().ToString();
        var start = script.IndexOf('{');
        return JObject.Parse(script.Substring(start, script.LastIndexOf('}') - start + 1));
    }

    [Fact]
    public void LocalRowsUseTheSameNamesAsColumnsWithoutAjax()
    {
        var table = Table().DataSource(new object[] { new Row { Name = "Ada" } });
        var options = Options(table);
        Assert.Null(options["ajax"]);
        Assert.Equal("name", (string)options["columns"][0]["data"]);
        Assert.Equal("Ada", (string)options["data"][0]["name"]);
        Assert.Contains("Ada", table.Render().ToString());

        table.DataSource(source => source.URL("/rows"));
        Assert.Null(Options(table)["data"]);
        table.DataSource(Array.Empty<object>());
        Assert.Null(Options(table)["ajax"]);
        Assert.Empty(Options(table)["data"]);
    }

    [Fact]
    public void RenderingDoesNotAccumulateCommandsOrWrapCallbacksAgain()
    {
        var table = Table()
            .Columns(c => c.Command(b => b.Text("Edit").OnClick("edit"))
                .CommandGroup(g => g.Text("Report").Item("Print", "printRow")))
            .DataSource(ds => ds.URL("/rows").Data("addParam"))
            .Filters(f => f.Add(x => x.Price).GreaterThan(0));

        var html = table.RenderHtml().ToString();
        var script = table.RenderScript().ToString();
        Assert.Equal(3, Regex.Matches(html, "<th>").Count);
        Assert.Equal(2, Regex.Matches(script, "defaultContent").Count);
        Assert.Single(Regex.Matches(script, @"d\.filters ="));
        Assert.Single(Regex.Matches(script, "addParam"));
        Assert.Equal(html + "\n" + script, table.Render().ToString());
        Assert.Equal(script, table.RenderScript().ToString());
        Assert.Equal(html, table.RenderHtml().ToString());
    }

    [Fact]
    public void TranslatedPaginationLabelsAreIncludedInTheLanguageOptions()
    {
        var options = Options(Table().Language(l => l.Paginate("İlk", "Son", "Sonraki", "Önceki")));
        var labels = options["language"]["paginate"];
        Assert.Equal("İlk", (string)labels["first"]);
        Assert.Equal("Son", (string)labels["last"]);
        Assert.Equal("Sonraki", (string)labels["next"]);
        Assert.Equal("Önceki", (string)labels["previous"]);
    }

    [Fact]
    public void PagingAndServerSideAreIndependentOfCallOrder()
    {
        var first = Options(Table().ServerSide(true).Paging(false));
        var second = Options(Table().Paging(false).ServerSide(true));
        Assert.True(JToken.DeepEquals(first, second));
        Assert.True((bool)first["serverSide"]);
        Assert.False((bool)first["paging"]);
    }

    [Theory]
    [InlineData("tr-TR")]
    [InlineData("en-US")]
    [InlineData("de-DE")]
    public void ChainedFiltersRoundTripAcrossCultures(string culture)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(culture);
            var date = new DateTime(2025, 12, 31, 13, 30, 1, 123);
            var script = Table().DataSource(ds => ds.URL("/rows"))
                .Filters(f => f.Add(r => r.Price).GreaterThan(10.5m).LessThan(15.5m)
                    .Add(r => r.Created).Equal(date))
                .RenderScript().ToString();
            var json = Regex.Match(script, @"d.filters = (\[.*?\])").Groups[1].Value;
            var filters = JsonConvert.DeserializeObject<List<DataFilter>>(json);
            Assert.Equal(new[] { "10.5", "15.5" }, filters.Take(2).Select(f => f.Value));
            Assert.Equal(DataOperand.GreaterThan, filters[0].Operand);
            Assert.Equal(DataOperand.LessThan, filters[1].Operand);

            var rows = new[]
            {
                new Row { Price = 10.5m, Created = date },
                new Row { Price = 12.5m, Created = date },
                new Row { Price = 12.5m, Created = date.Date },
                new Row { Price = 15.5m, Created = date }
            };
            var result = rows.AsQueryable().ToDataResult(new DataRequest { Filters = filters });
            Assert.Same(rows[1], Assert.Single(result.data));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
