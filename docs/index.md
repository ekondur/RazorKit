---
icon: material/home-outline
---

# Welcome to RazorKit

RazorKit is a collection of lightweight, fluent-style Razor HTML helpers that make it easy for developers to integrate popular JavaScript libraries into their ASP.NET applications. 
With RazorKit, you can quickly implement features from libraries like [Chart.js](https://ekondur.github.io/RazorKit/chartjs/) and [DataTables](https://ekondur.github.io/RazorKit/datatables/), without the hassle of writing complex JavaScript or HTML code manually.

<div class="grid cards" markdown>

-   :octicons-table-24:{ .lg .middle } __DataTables__

    ---

    ```RazorKit.DataTables``` is a powerful library that simplifies the integration of the jQuery DataTables
	library into Razor views. With a fluent builder style, developers can effortlessly create highly functional and customizable data tables.

    [:octicons-arrow-right-24: Getting started](datatables/index.md)

-   :simple-chartdotjs:{ .lg .middle } __ChartJs__

    ---

    ```RazorKit.ChartJs``` is a powerful library that simplifies the integration of the Chart.js library into Razor views. 
	With a fluent builder style, developers can effortlessly create highly functional and customizable charts.

    [:octicons-arrow-right-24: Getting started](chartjs/index.md)

-   :material-disc-alert:{ .lg .middle } __SweetAlert2__

    ---

    ```RazorKit.SweetAlert2``` is a lightweight and intuitive library that allows developers to create and configure beautiful SweetAlert2
	alerts directly in Razor views using a fluent builder style. Simplify the process of creating highly customizable and interactive alerts in your ASP.NET MVC projects!

    [:octicons-arrow-right-24: Getting started](sweetalert2/index.md)

-   :material-form-select:{ .lg .middle } __Tom Select__

    ---

    `RazorKit.TomSelect` adds model-bound selects, remote search, tags, templates and all bundled Tom Select plugins through a fluent Razor API.

    [:octicons-arrow-right-24: Getting started](tomselect/index.md)

</div>

## Compatibility

RazorKit **{{version:razorkit}}** supports MVC 5 on .NET Framework 4.8 and ASP.NET Core MVC on .NET 8 and .NET 10. The table lists the browser libraries used by the [sample app](https://github.com/ekondur/RazorKit/tree/main/test/Web). Load the scripts and styles separately from the NuGet packages.

| NuGet package | Tested JavaScript dependencies | Setup |
| --- | --- | --- |
| [RazorKit.DataTables](https://www.nuget.org/packages/RazorKit.DataTables/{{version:razorkit}}) | jQuery {{version:jquery}} and DataTables {{version:datatables}} | [Tables and extensions](datatables/index.md#setup) |
| [RazorKit.ChartJs](https://www.nuget.org/packages/RazorKit.ChartJs/{{version:razorkit}}) | Chart.js {{version:chartjs}} | [Charts](chartjs/index.md#setup) |
| [RazorKit.SweetAlert2](https://www.nuget.org/packages/RazorKit.SweetAlert2/{{version:razorkit}}) | SweetAlert2 {{version:sweetalert2}} | [Alerts](sweetalert2/index.md#setup) |
| [RazorKit.TomSelect](https://www.nuget.org/packages/RazorKit.TomSelect/{{version:razorkit}}) | Tom Select {{version:tomselect}} | [Select controls](tomselect/index.md#installation) |

[Third-party licenses](assets/vendor/THIRD-PARTY-NOTICES.txt)
