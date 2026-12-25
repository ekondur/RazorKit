---
search:
  boost: 1.5
description: Install RazorKit.ChartJs, configure Chart.js datasets in C# and preview a responsive sales chart in an MVC view.
icon: material/chart-line
---

# RazorKit.ChartJs

[RazorKit.ChartJs](https://www.nuget.org/packages/RazorKit.ChartJs) is a powerful library that simplifies the integration of the [Chart.js](https://www.chartjs.org/) library into Razor views. With a fluent builder style, developers can effortlessly create highly functional and customizable charts.

## Live example

Toggle Online or Retail in the legend, or use the series buttons below the chart. Use the Razor tab in an MVC view or combine the HTML and JavaScript tabs for a standalone example. Load the dependencies in the [setup instructions](#setup) first.

<!-- demo:chart -->

[Playground](../playground/index.md?package=chartjs) · [API reference](../api/chartjs.md) · [Use this helper in a dashboard](../guides/dashboard.md) · [Troubleshoot Chart.js](../guides/troubleshooting.md#chartjs)

## Features
- **Fluent API:** Create charts using an intuitive builder pattern.
- **Customization:** Easily configure datasets, options, and advanced features.
- **Integration:** Designed to work seamlessly with Chart.js.

## Setup

Install the NuGet package:

```bash
dotnet add package RazorKit.ChartJs
```
Or via the NuGet Package Manager:
```bash
PM> Install-Package RazorKit.ChartJs
```

Add needed script and style links to layout: [Reference:](https://www.chartjs.org/docs/latest/getting-started/installation.html)

```html
<script src="https://cdn.jsdelivr.net/npm/chart.js@{{version:chartjs}}/dist/chart.umd.min.js"></script>
```

## Usage
It is easy to implement with html helper:

```cs title="cshtml" linenums="1"
@using RazorKit

@(Html.Chart("canvasId")
    .Data(d => d
        .Labels("January", "February", "March", "April", "May", "June", "July")
        .Datasets(ds => ds
            .Line()
            .Label("Line Chart")
            .Data(65, 59, 80, 81, 56, 55, 40)
        )
    )
    .Render()
)
```

## Chart defaults in 2.2.1

[Updated in 2.2.1](../releases/index.md#v2-2-1){ .rk-version-badge }

RazorKit infers the root chart type when every dataset uses the same type. Pie, doughnut and polar area charts now use Chart.js defaults for category legends and aspect ratio. Mixed charts keep per-dataset defaults. Use `.Type(ChartType.Bar)` to select root defaults explicitly without changing individual dataset types.

When every dataset specifies the same index axis, RazorKit also uses it for named scales. Set `.Options(o => o.IndexAxis(IndexAxis.Y))` to choose an explicit default.

The following horizontal bar example uses index interaction on the category axis.

```cshtml
@using RazorKit

@(Html.Chart("sales")
    .Type(ChartType.Bar)
    .Data(d => d.Labels("January", "February")
        .Datasets(ds => ds.Bar().IndexAxis(IndexAxis.Y).Data(65, 59)))
    .Options(o => o
        .Interaction(i => i.Mode(InteractionMode.Index).Axis(Axis.Y))
        .Plugins(p => p.Tooltip(t => t.BackgroundColor("#243450").BorderColor("#88bbef").BorderWidth(1))))
    .Render())
```

Canvas IDs and chart data are encoded during rendering. Callback and segment expressions are executable JavaScript. Supply only trusted application code to those methods. A literal closing script tag inside an expression is rejected.
