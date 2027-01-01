using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RazorKit.ChartJs.Builders;
using Xunit;

namespace RazorKit.ChartJs.UnitTests;

public class RenderingTests
{
    [Fact]
    public void RemoteChartMappingIsOptIn()
    {
        Assert.DoesNotContain("fetch(", Chart().Render().ToString());
        var html = Chart().Type(ChartType.Line).DataSource(d => d.Url("/api?q=</script>")
            .LabelsField("sales.months").DatasetsField("sales.lines").OnError("app.error")).Render().ToString();
        Assert.Contains("sales.months", html);
        Assert.Contains("sales.lines", html);
        Assert.DoesNotContain("q=</script>", html);
        Assert.Contains("chart.reloadData", html);
        Assert.Throws<InvalidOperationException>(() => Chart().DataSource(d => d.Url(" ")));
        Assert.Throws<ArgumentException>(() => Chart().DataSource(d => d.OnError("alert(1)")));
    }

    [Fact]
    public void FractionalScalesAndCanvasOptions()
    {
        var options = Config(Chart().Options(o => o.DevicePixelRatio(1.5).Normalized(false)
            .Scales(s => s.ScaleId("y").Min(-0.25).Max(1.75).SuggestedMax(1.5).SuggestedMin(0.1))))["options"];
        Assert.Equal(1.5, (double)options["devicePixelRatio"]);
        Assert.False((bool)options["normalized"]);
        Assert.Equal(-0.25, (double)options.SelectToken("scales.y.min"));
        Assert.Equal(1.5, (double)options.SelectToken("scales.y.suggestedMax"));
        Assert.Throws<ArgumentOutOfRangeException>(() => Chart().Options(o => o.DevicePixelRatio(0)));
    }

    private static ChartBuilder Chart() => RKHelperExtensions.Chart(null, "sales");

    private static JObject Config(ChartBuilder builder)
    {
        var html = builder.Render().ToString();
        var start = html.IndexOf('{');
        return JObject.Parse(html.Substring(start, html.LastIndexOf('}') - start + 1));
    }

    [Fact]
    public void InfersCommonTypeWithoutRetainingItAfterDataChanges()
    {
        var builder = Chart();
        Assert.Null(Config(builder)["type"]);
        builder.Data(d => d.Datasets(ds => { ds.PolarArea(); ds.PolarArea(); }));
        Assert.Equal("polarArea", (string)Config(builder)["type"]);
        builder.Data(d => d.Datasets(ds => { ds.Bar(); ds.Line(); }));
        Assert.Null(Config(builder)["type"]);
        var mixed = Config(builder.Type(ChartType.Bar));
        Assert.Equal("bar", (string)mixed["type"]);
        Assert.Equal("line", (string)mixed.SelectToken("data.datasets[1].type"));
        Assert.Null(mixed["explicitType"]);
        Assert.Throws<ArgumentOutOfRangeException>(() => builder.Type((ChartType)999));
    }

    [Fact]
    public void CommonAxisAppliesToNamedScalesWithoutMutatingBuilderOptions()
    {
        var builder = Chart().Options(o => o.Scales(s => s.ScaleId("x").BeginAtZero(true)))
            .Data(d => d.Datasets(ds => ds.Bar().IndexAxis(IndexAxis.Y)));
        var options = Config(builder)["options"];
        Assert.Equal("y", (string)options["indexAxis"]);
        Assert.True((bool)options.SelectToken("scales.x.beginAtZero"));
        builder.Data(d => d.Datasets(ds => ds.Bar()));
        Assert.Null(Config(builder)["options"]["indexAxis"]);
        builder.Options(o => o.IndexAxis(IndexAxis.X))
            .Data(d => d.Datasets(ds => ds.Bar().IndexAxis(IndexAxis.Y)));
        Assert.Equal("x", (string)Config(builder)["options"]["indexAxis"]);
    }

    [Theory]
    [InlineData(InteractionMode.Index, "index")]
    [InlineData(InteractionMode.Point, "point")]
    [InlineData(InteractionMode.Nearest, "nearest")]
    [InlineData(InteractionMode.Dataset, "dataset")]
    [InlineData(InteractionMode.X, "x")]
    [InlineData(InteractionMode.Y, "y")]
    public void UsesChartJsModeNames(InteractionMode mode, string expected)
    {
        var config = Config(Chart().Options(o => o.Interaction(i => i.Mode(mode))));
        Assert.Equal(expected, (string)config.SelectToken("options.interaction.mode"));
    }

    [Fact]
    public void AxisTicksAndDatasetStylesUseChartJsNames()
    {
        var config = Config(Chart().Data(d => d.Datasets(ds =>
        {
            ds.Bar().IndexAxis(IndexAxis.Y).BorderSkipped(Skipped.Start);
            ds.Line().IndexAxis(IndexAxis.X).PointStyle(PointStyle.Circle);
            ds.Bar().BorderSkipped(false);
        })).Options(o => o.Scales(s => s.ScaleId("x")
            .Ticks(t => t.Align(TicksAlign.Inner).CrossAlign(TicksCrossAlign.Far)))));
        var datasets = config.SelectToken("data.datasets");
        Assert.Equal("y", (string)datasets[0]["indexAxis"]);
        Assert.Equal("start", (string)datasets[0]["borderSkipped"]);
        Assert.Equal("x", (string)datasets[1]["indexAxis"]);
        Assert.Equal("circle", (string)datasets[1]["pointStyle"]);
        Assert.False((bool)datasets[2]["borderSkipped"]);
        var ticks = config.SelectToken("options.scales.x.ticks");
        Assert.Equal("inner", (string)ticks["align"]);
        Assert.Equal("far", (string)ticks["crossAlign"]);
    }

    [Fact]
    public void TooltipColorsAreIndependent()
    {
        var config = Config(Chart().Options(o => o.Plugins(p => p.Tooltip(t =>
            t.BorderColor("red").BackgroundColor("blue")))));
        var tooltip = config.SelectToken("options.plugins.tooltip");
        Assert.Equal("blue", (string)tooltip["backgroundColor"]);
        Assert.Equal("red", (string)tooltip["borderColor"]);
    }

    [Fact]
    public void EncodesCanvasAndLabelsForTheirOwnContexts()
    {
        const string id = "a\"<&'b";
        const string label = "</script><em>Sales & costs</em>";
        var builder = RKHelperExtensions.Chart(null, id)
            .Data(d => d.Labels(label).Datasets(ds => ds.Line().Label(label).Data(1.25)));
        var html = builder.Render().ToString();
        Assert.Contains("id=\"a&quot;&lt;&amp;&#39;b\"", html);
        Assert.Contains(@"getElementById(""a\u0022\u003c\u0026\u0027b"")", html);
        Assert.DoesNotContain(label, html);
        Assert.Equal(label, (string)Config(builder).SelectToken("data.labels[0]"));
        Assert.Equal(label, (string)Config(builder).SelectToken("data.datasets[0].label"));
        Assert.Equal(html, builder.Render().ToString());
    }

    [Fact]
    public void ExternalCanvasPreservesCallbacksAndRejectsClosingScriptTags()
    {
        var builder = RKHelperExtensions.Chart(null, "external", false);
        var html = builder.Options(o => o.OnClick("handlers.select")).Render().ToString();
        Assert.DoesNotContain("<canvas", html);
        Assert.Contains("\"onClick\": handlers.select", html);
        Assert.Throws<JsonSerializationException>(() =>
            builder.Options(o => o.OnClick("</ScRiPt>")).Render());
    }
}
