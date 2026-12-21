using RazorKit.DataTables.Data;
using Xunit;

namespace RazorKit.DataTables.UnitTests;

public class ServerSideTests
{
    private class Row
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Rank { get; set; }
    }

    private static IQueryable<Row> Rows => new[]
    {
        new Row { Id = 3, Name = null, Rank = null },
        new Row { Id = 2, Name = "Ada", Rank = 1 },
        new Row { Id = 1, Name = "Adam", Rank = 1 },
        new Row { Id = 4, Name = "Ege", Rank = 2 }
    }.AsQueryable();

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void PagingUsesStartAndLengthIndependentlyOfDraw(int draw)
    {
        var result = Rows.ToDataResult(new DataRequest
        {
            Draw = draw, Start = 1, Length = 1,
            Columns = { new DataColumn { Name = "Id" } },
            Filters = { new DataFilter { Field = "Id", Operand = DataOperand.GreaterThan, Value = "1" } }
        });

        Assert.Equal(draw, result.draw);
        Assert.Equal(4, result.recordsTotal);
        Assert.Equal(3, result.recordsFiltered);
        Assert.Equal(3, Assert.Single(result.data).Id);
    }

    [Theory]
    [InlineData(-1, 4)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(20, 2)]
    public void MissingCollectionsAndEmptyPagesAreSupported(int length, int count)
    {
        var result = Rows.ToDataResult(new DataRequest
        {
            Draw = 1, Start = 2, Length = length, Columns = null, Filters = null, Order = null
        });
        Assert.Equal(count, result.data.Count);
        Assert.Equal(4, result.recordsFiltered);
    }

    [Fact]
    public void ClientRequestsWithoutPagingAreDistinctFromServerRequestsWithMissingOrZeroLength()
    {
        Assert.Equal(Rows.Select(r => r.Id), Rows.ToDataResult(new DataRequest()).data.Select(r => r.Id));
        Assert.Empty(Rows.ToDataResult(new DataRequest { Draw = 1 }).data);
        Assert.Empty(Rows.ToDataResult(new DataRequest { Length = 0 }).data);
    }

    [Fact]
    public void RejectsInvalidArguments()
    {
        Assert.Throws<ArgumentNullException>(() => RKDataExtensions.ToDataResult<Row>(null, new DataRequest()));
        Assert.Throws<ArgumentNullException>(() => Rows.ToDataResult(null));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rows.ToDataResult(new DataRequest { Start = -1 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rows.ToDataResult(new DataRequest { Length = -2 }));
    }

    [Fact]
    public void GlobalSearchUsesOrAcrossTypesAndAndWithColumnSearch()
    {
        var request = new DataRequest
        {
            Search = new DataSearch { Value = "Ada" },
            Columns =
            {
                new DataColumn { Name = "Id", Searchable = true },
                new DataColumn { Name = "DisplayName", Data = "name", Searchable = true },
                new DataColumn { Name = "Rank", Searchable = true },
                new DataColumn { Name = "Hidden", Searchable = false }
            }
        };

        Assert.Equal(2, Rows.ToDataResult(request).recordsFiltered);
        request.Columns[0].Search = new DataSearch { Value = "2" };
        Assert.Equal("Ada", Assert.Single(Rows.ToDataResult(request).data).Name);
        request.Search.Value = "1";
        Assert.Equal("Ada", Assert.Single(Rows.ToDataResult(request).data).Name);
        request.Columns[0].Search.Value = "not an integer";
        Assert.Empty(Rows.ToDataResult(request).data);
    }

    [Theory]
    [InlineData(DataOperand.Contains, "da", 2)]
    [InlineData(DataOperand.StartsWith, "Ad", 2)]
    [InlineData(DataOperand.EndsWith, "am", 1)]
    public void NullStringsDoNotMatchTextFilters(DataOperand operand, string value, int count)
    {
        var result = Rows.ToDataResult(new DataRequest
        {
            Filters = { new DataFilter { Field = "Name", Operand = operand, Value = value } }
        });
        Assert.Equal(count, result.recordsFiltered);
    }

    [Theory]
    [InlineData("Rank", DataOperand.GreaterThan, "1", 1)]
    [InlineData("Rank", DataOperand.Equal, "1", 2)]
    [InlineData("Id", DataOperand.Contains, "1", 0)]
    [InlineData("Id", DataOperand.Equal, "bad", 0)]
    [InlineData("Id", DataOperand.Equal, null, 0)]
    [InlineData("Id", (DataOperand)99, "1", 0)]
    [InlineData("Missing", DataOperand.Equal, "1", 0)]
    [InlineData("Name", DataOperand.GreaterThan, "Ada", 0)]
    public void InvalidFiltersCannotBroadenResults(string field, DataOperand operand, string value, int count)
    {
        var result = Rows.ToDataResult(new DataRequest
        {
            Filters = { new DataFilter { Field = field, Operand = operand, Value = value } }
        });
        Assert.Equal(count, result.data.Count);
    }

    [Fact]
    public void OrdersByMultipleKeysIgnoringInvalidIndexesAndDisabledColumns()
    {
        var result = Rows.ToDataResult(new DataRequest
        {
            Draw = 1, Length = -1,
            Columns =
            {
                new DataColumn { Name = "Name", Orderable = false },
                new DataColumn { Name = "Rank" },
                new DataColumn { Name = "Identifier", Data = "id" },
                new DataColumn { Name = "Unknown" }
            },
            Order =
            {
                null,
                new DataOrder { Column = -1, Dir = "asc" },
                new DataOrder { Column = 4, Dir = "desc" },
                new DataOrder { Column = 3, Dir = "desc" },
                new DataOrder { Column = 0, Dir = "asc" },
                new DataOrder { Column = 2, Dir = "invalid" },
                new DataOrder { Column = 1, Dir = "DESC" },
                new DataOrder { Column = 2, Dir = "asc" }
            }
        });
        Assert.Equal(new[] { 4, 1, 2, 3 }, result.data.Select(row => row.Id));
    }

    [Fact]
    public void DefaultOrderingSkipsCommandColumnsAndHandlesMissingNames()
    {
        var request = new DataRequest { Draw = 1, Length = 2, Columns = { new DataColumn() } };
        Assert.Equal(new[] { 3, 2 }, Rows.ToDataResult(request).data.Select(row => row.Id));
        request.Columns.Add(null);
        request.Columns.Add(new DataColumn { Data = "id" });
        Assert.Equal(new[] { 1, 2 }, Rows.ToDataResult(request).data.Select(row => row.Id));
    }
}
