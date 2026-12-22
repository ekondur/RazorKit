using Newtonsoft.Json;
using RazorKit.DataTables.Data;
using Xunit;

namespace RazorKit.DataTables.UnitTests;

public class ColumnFilterTests
{
    private class Row
    {
        public int? Rank { get; set; }
        public string Name { get; set; }
    }

    private static readonly IQueryable<Row> Rows = new[]
    {
        new Row { Rank = 1, Name = "A" },
        new Row { Rank = 2, Name = "B,C" },
        new Row { Rank = 3, Name = "D" },
        new Row()
    }.AsQueryable();

    [Fact]
    public void StaticFiltersRoundTripAsTypedPredicates()
    {
        var script = RKHelperExtensions.DataTable<Row>(null)
            .Columns(c => c.Field(r => r.Rank))
            .DataSource(ds => ds.URL("/rows"))
            .Filters(f => f.Add(r => r.Rank).Between(1, 2).In(new[] { 1, 2, 3 })
                .Add(r => r.Name).NotIn("A", "D"))
            .RenderScript().ToString();
        var json = script.Split(new[] { "d.filters = " }, StringSplitOptions.None)[1].Split(';')[0];
        var filters = JsonConvert.DeserializeObject<List<DataFilter>>(json);
        var result = Rows.ToDataResult(new DataRequest { Filters = filters });
        Assert.Equal("B,C", Assert.Single(result.data).Name);
    }

    [Theory]
    [InlineData(DataOperand.Between, "1", "2", 2)]
    [InlineData(DataOperand.Between, "2", "1", 0)]
    [InlineData(DataOperand.NotIn, "1", "oops", 0)]
    [InlineData(DataOperand.In, "1", "oops", 0)]
    [InlineData(DataOperand.NotIn, "1", "2", 2)]
    [InlineData(DataOperand.In, "2", "2", 1)]
    public void SetsAndRangesHandleNullableNumbers(DataOperand op, string a, string b, int count)
    {
        var filter = new DataFilter { Field = "Rank", Operand = op, Values = new[] { a, b } };
        Assert.Equal(count, Rows.ToDataResult(new DataRequest { Filters = { filter } }).recordsFiltered);
        filter.Values = Array.Empty<string>();
        Assert.Empty(Rows.ToDataResult(new DataRequest { Filters = { filter } }).data);
    }

    [Fact]
    public void IsNullSupportsReferenceAndNullableProperties()
    {
        var request = new DataRequest();
        foreach (var field in new[] { "Rank", "Name" })
            request.Filters.Add(new DataFilter { Field = field, Operand = DataOperand.IsNull });
        Assert.Null(Assert.Single(Rows.ToDataResult(request).data).Name);
    }

    [Fact]
    public void ControlsAreOptInAndEscapeInlineScriptValues()
    {
        var table = RKHelperExtensions.DataTable<Row>(null);
        Assert.DoesNotContain("rk-column-filters", table.RenderScript().ToString());
        table.Columns(c => c.Field(r => r.Name).Filter(f => f.MultiSelect("</script>", "B,C")))
            .SearchDelay(150).ClearFiltersText("Reset");
        var script = table.RenderScript().ToString();
        Assert.Contains("rk-column-filters", script);
        Assert.Contains("\\u003c/script\\u003e", script);
        Assert.Contains("Reset", script);
        Assert.Contains("\"searchDelay\": 150", script);
        Assert.Equal(script, table.RenderScript().ToString());
        Assert.Throws<ArgumentOutOfRangeException>(() => table.SearchDelay(-1));
    }
}
