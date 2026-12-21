# Welcome to RazorKit

RazorKit is a collection of lightweight, fluent-style Razor HTML helpers that make it easy for developers to integrate popular JavaScript libraries into their ASP.NET applications. 
With RazorKit, you can quickly implement features from libraries like [Chart.js](https://ekondur.github.io/RazorKit/chartjs/) and [DataTables](https://ekondur.github.io/RazorKit/datatables/), without the hassle of writing complex JavaScript or HTML code manually.

## Using Tom Select

Install `RazorKit.TomSelect`, load Tom Select's JavaScript/CSS, and configure a model-bound select:

```csharp
@(Html.TomSelectFor(m => m.CategoryId)
    .Options(o => o.Add("1", "Books").Add("2", "Music"))
    .Placeholder("Choose a category")
    .Plugins(p => p.ClearButton())
    .Render())
```

Supports multiple selection, option creation, remote search, custom templates, callbacks and all bundled plugins. [Setup and examples](src/TomSelect/README.md) · [Full documentation](https://ekondur.github.io/RazorKit/tomselect/).

## Running examples and tests

With Node.js 22 and npm installed for the example assets, run `dotnet run --project test/Web --launch-profile http` and open http://localhost:5161. The shared application's home page links to **DataTables, Chart.js, SweetAlert2 and Tom Select**. See [test instructions](test/README.md) for unit tests and automated Playwright browser tests.

## Using DataTables

Install the [RazorKit.DataTables](https://www.nuget.org/packages/RazorKit.DataTables/) package from nuget.

```
PM> Install-Package RazorKit.DataTables
```

Add related scripts and style links and implement. [Reference:](https://datatables.net/)


```csharp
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
.Render())
```

```csharp
using RazorKit.DataTables;

[HttpPost]
public JsonResult GetDataResult(DataRequest request)
{
    var result = ctx.People.ToDataResult(request);
    return Json(result);
}
``` 

## Using ChartJs

Install the [RazorKit.ChartJs](https://www.nuget.org/packages/RazorKit.ChartJs/) package from nuget.

```
PM> Install-Package RazorKit.ChartJs
```

Add related scripts and implement. [Reference:](https://www.chartjs.org/docs/latest/getting-started/)

```csharp
<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

@using RazorKit

@(Html.Chart("canvasId")
    .Data(d => d
        .Labels("January", "February", "March", "April", "May", "June", "July")
        .Datasets(ds => ds
            .Line()
            .Label("Line Chart")
            .Data(65, 59, 80, 81, 56, 55, 40)))
    .Render())
```

## Using SweetAlert2

Install the [RazorKit.SweetAlert2](https://www.nuget.org/packages/RazorKit.SweetAlert2/) package from nuget.

```
PM> Install-Package RazorKit.SweetAlert2
```

Add related scripts and implement. [Reference:](https://sweetalert2.github.io/#download)

```csharp
<button id="alertButton">Show Alert</button>

@using RazorKit

@{
    var alert = 
    Html.Swal()             
    .Title("Good job!")
    .Text("You clicked the button!")
    .Icon("question")
    .Footer("footer of the alert");
}

<script>
    document.getElementById('alertButton').addEventListener('click', function () {
        @alert.Fire()
    });
</script>
```
