---
search:
  boost: 1.5
description: Install RazorKit.DataTables, load the required scripts and try sorting, searching and paging local rows in ASP.NET MVC.
icon: material/table-large
---

# RazorKit.DataTables

[RazorKit.DataTables](https://www.nuget.org/packages/RazorKit.DataTables) is a powerful library that simplifies the integration of the [jQuery DataTables](https://datatables.net/) library into Razor views. With a fluent builder style, developers can effortlessly create highly functional and customizable data tables.

## Live example

Sort any column, search for Office or move to the next page. The table uses six local records. Use the Razor tab in an MVC view or combine the HTML and JavaScript tabs for a standalone example. Load the dependencies in the [setup instructions](#setup) first.

<!-- demo:table -->

[Playground](../playground/index.md?package=datatables) · [API reference](../api/datatables.md) · [Use this helper in a dashboard](../guides/dashboard.md) · [Troubleshoot DataTables](../guides/troubleshooting.md#datatables)

## Features
- **Fluent API:** Create tables using an intuitive builder pattern.
- **Customization:** Easily configure columns, data sources, and advanced features.
- **Integration:** Designed to work seamlessly with jQuery DataTables.
- **Data Manipulation:** ```ToDataResult``` is typically used to transform data (such as collections or query results) into a structured result that DataTables can consume,
 especially when dealing with server-side operations such as paging, filtering, and sorting.

## Setup

Install the NuGet package:

```bash
dotnet add package RazorKit.DataTables
```
Or via the NuGet Package Manager:
```bash
PM> Install-Package RazorKit.DataTables
```

Load jQuery before DataTables and both scripts before calling `Render()`. If your layout already includes jQuery, use that instance. Loading it twice can remove the registered DataTables plugin.

```html
<link rel="stylesheet" href="https://cdn.datatables.net/{{version:datatables}}/css/dataTables.dataTables.min.css" />
<script src="https://code.jquery.com/jquery-{{version:jquery}}.min.js"></script>
<script src="https://cdn.datatables.net/{{version:datatables}}/js/dataTables.min.js"></script>
```

### Optional dependencies

Use the [DataTables download builder](https://datatables.net/download/) to select matching CSS and JavaScript files. Load each extension after DataTables and before the table script.

| Feature | Additional files |
| --- | --- |
| [Export buttons](extensions/buttons.md) | Buttons core, HTML5 export module for CSV, Excel and PDF, print module for printing |
| Excel and PDF | Load JSZip for Excel and pdfmake with its font bundle for PDF before the HTML5 export module |
| [Responsive](extensions/responsive.md), [FixedHeader](extensions/fixedheader.md), [ColReorder](extensions/colreorder.md) | Include the matching extension scripts and styles |
| [Date display formats](columns.md#displayformat) | Moment.js |
| [Tom Select filters](filters.md#razorkittomselect) | [Tom Select assets](../tomselect/index.md#installation) and a select rendered before the table |

See the [sample layout](https://github.com/ekondur/RazorKit/blob/main/test/Web/Views/Shared/_Layout.cshtml) for a local setup.

## Usage
It is easy to implement with html helper:

```cs title="cshtml" linenums="1"
@using RazorKit

@(Html.DataTable<Person>()
	.Columns(c =>
	{
		c.Field(f => f.Id).Visible(false);
		c.Field(f => f.Name).Title("Name");
	})
	.DataSource(ds => ds
		.URL(Url.Action("GetDataResult"))
		.Method("POST")
		.Naming(Convention.CamelCase))
	.ServerSide(true)
	.Render()
)
```

If you want to perform the request on backend, just call `ToDataResult()` return the response:

```cs title="controller" linenums="1"
using RazorKit.DataTables;

[HttpPost]
public JsonResult GetDataResult(DataRequest request)
{
	 var result = ctx.People.ToDataResult(request);
	 return Json(result);
}
``` 