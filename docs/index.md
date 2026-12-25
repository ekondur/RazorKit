---
description: Build interactive tables, charts, dialogs and searchable selects with fluent C# in ASP.NET MVC. Try RazorKit examples and copy Razor code.
title: RazorKit
icon: material/home-outline
hide:
  - navigation
  - toc
---

<div class="rk-home" markdown>
<div class="rk-hero" markdown>
<div markdown>

<span class="rk-kicker">ASP.NET MVC &nbsp; / &nbsp; ASP.NET Core</span>

# RazorKit <small>v{{version:razorkit}}</small> { #welcome-to-razorkit }

Build interactive tables, charts, dialogs and selects with fluent C# in your Razor views.

[Open Playground :material-arrow-right:](playground/index.md){ .md-button .md-button--primary }
[Quickstart](guides/index.md){ .md-button }

</div>
<div class="rk-editor" markdown>

<span class="rk-file">Sales.cshtml</span>

```cshtml
@using RazorKit

@(Html.Chart("sales")
    .Data(d => d.Labels("Jan", "Feb", "Mar")
        .Datasets(ds => ds.Line()
            .Data(24, 38, 32)))
    .Render())
```

</div>
</div>

## Live examples

Try each control here, then open its guide for the Razor and JavaScript code. All examples run in your browser with sample data. Browse the [API reference](api/index.md) or check [compatible versions](#compatibility) before installing.

<div class="rk-grid" markdown>

<section class="rk-card rk-table-card" markdown>

### :octicons-table-24: DataTables

Sort by stock or search for Travel.

<!-- preview:table -->

<div class="rk-links" markdown>

[View code :material-arrow-right:](datatables/index.md#live-example)
[Setup](datatables/index.md#setup)
[NuGet :material-open-in-new:](https://www.nuget.org/packages/RazorKit.DataTables/{{version:razorkit}})

</div>
</section>

<section class="rk-card rk-chart-card" markdown>

### :simple-chartdotjs: Chart.js

Compare monthly sales. Toggle a series in the legend.

<!-- preview:chart -->

<div class="rk-links" markdown>

[View code :material-arrow-right:](chartjs/index.md#live-example)
[Setup](chartjs/index.md#setup)
[NuGet :material-open-in-new:](https://www.nuget.org/packages/RazorKit.ChartJs/{{version:razorkit}})

</div>
</section>

<section class="rk-card rk-alert-card" markdown>

### :material-message-alert-outline: SweetAlert2

Save, discard or keep editing a sample draft.

<!-- preview:alert -->

<div class="rk-links" markdown>

[View code :material-arrow-right:](sweetalert2/index.md#live-example)
[Setup](sweetalert2/index.md#setup)
[NuGet :material-open-in-new:](https://www.nuget.org/packages/RazorKit.SweetAlert2/{{version:razorkit}})

</div>
</section>

<section class="rk-card rk-select-card" markdown>

### :material-form-select: Tom Select

Search and select up to four languages.

<!-- preview:select -->

<div class="rk-links" markdown>

[View code :material-arrow-right:](tomselect/index.md#live-example)
[Setup](tomselect/index.md#installation)
[NuGet :material-open-in-new:](https://www.nuget.org/packages/RazorKit.TomSelect/{{version:razorkit}})

</div>
</section>

</div>
</div>

## Build with all four packages

[Explore recipes](recipes/index.md) for editable tables, live chart updates, remote options and confirmation dialogs.

[Build an inventory dashboard](guides/dashboard.md) that filters a table, updates a chart and asks before clearing the filters. See the [troubleshooting guide](guides/troubleshooting.md) if a control fails to load.

## Compatibility

[Changelog](releases/index.md) · [Migration guide](releases/migration.md)

RazorKit **{{version:razorkit}}** supports MVC 5 on .NET Framework 4.8 and ASP.NET Core MVC on .NET 8 and .NET 10. The table lists the browser libraries used by the [sample app](https://github.com/ekondur/RazorKit/tree/main/test/Web). Load the scripts and styles separately from the NuGet packages.

| NuGet package | Tested JavaScript dependencies | Setup |
| --- | --- | --- |
| [RazorKit.DataTables](https://www.nuget.org/packages/RazorKit.DataTables/{{version:razorkit}}) | jQuery {{version:jquery}} and DataTables {{version:datatables}} | [Tables and extensions](datatables/index.md#setup) |
| [RazorKit.ChartJs](https://www.nuget.org/packages/RazorKit.ChartJs/{{version:razorkit}}) | Chart.js {{version:chartjs}} | [Charts](chartjs/index.md#setup) |
| [RazorKit.SweetAlert2](https://www.nuget.org/packages/RazorKit.SweetAlert2/{{version:razorkit}}) | SweetAlert2 {{version:sweetalert2}} | [Alerts](sweetalert2/index.md#setup) |
| [RazorKit.TomSelect](https://www.nuget.org/packages/RazorKit.TomSelect/{{version:razorkit}}) | Tom Select {{version:tomselect}} | [Select controls](tomselect/index.md#installation) |

[Third-party licenses](assets/vendor/THIRD-PARTY-NOTICES.txt) · [jQuery license](assets/lib/jquery/LICENSE.txt) · [Tom Select license](assets/lib/tom-select/LICENSE)
