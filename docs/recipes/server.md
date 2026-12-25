---
description: Page and filter a DataTables grid with an ASP.NET Core MVC controller and RazorKit ToDataResult.
---

# Server-side tables

Use this recipe when the browser should request a page at a time. It requires an ASP.NET Core MVC app with [DataTables installed](../datatables/index.md#setup), default JSON camel casing and conventional controller routes. GitHub Pages serves static files, so run this example in your MVC app.

## Create the controller

Save this as `Controllers/InventoryController.cs`. The six sample products let you test paging without a database.

```csharp
using Microsoft.AspNetCore.Mvc;
using RazorKit.DataTables;
using System.Linq;

public record InventoryRow(string Product, int Stock);

public class InventoryController : Controller
{
    public IActionResult Index() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Rows(DataRequest request)
    {
        if (!ModelState.IsValid || request.Start < 0 ||
            request.Length < 1 || request.Length > 100)
            return BadRequest();

        var rows = new InventoryRow[] {
            new("Atlas", 18), new("Breeze", 7), new("Cedar", 24),
            new("Delta", 12), new("Ember", 9), new("Flint", 5)
        };
        return Json(rows.AsQueryable().ToDataResult(request));
    }
}
```

In a database-backed action, authorize the request and restrict the query to permitted records before projecting to `InventoryRow`. Keep it as an `IQueryable` through [filtering and paging](../datatables/datasource.md#server-side-requests). Check your provider's query translation and limit expensive searches.

## Render the table

Save this as `Views/Inventory/Index.cshtml`. Register request handlers between `RenderHtml` and `RenderScript` so they run on the first draw. The token name assumes the ASP.NET Core antiforgery defaults.

```cshtml
@using RazorKit
@{
    var grid = Html.DataTable<InventoryRow>().Name("inventoryRows")
        .Columns(c => c.Field(x => x.Product).Field(x => x.Stock))
        .DataSource(s => s.URL(Url.Action("Rows", "Inventory")).Method("POST"))
        .ServerSide(true).Processing(true).PageLength(3)
        .LengthMenu(menu => menu.Items(3, 5));
}
<div id="inventory-token">@Html.AntiForgeryToken()</div>
<button id="reload-stock" type="button">Reload stock</button>
<output id="error" role="alert"></output>
@grid.RenderHtml()
<script>
    const error = document.getElementById("error");
    $("#inventoryRows").on("preXhr.dt", (event, settings, data) => {
        data.__RequestVerificationToken =
            document.querySelector("#inventory-token input").value;
    }).on("xhr.dt", (event, settings, json) => {
        error.textContent = json ? "" : "Could not load stock. Try reloading.";
        if (!json) return true;
    });
    document.getElementById("reload-stock").onclick = () =>
        $("#inventoryRows").DataTable().ajax.reload(null, false);
</script>
@grid.RenderScript()
```

## Check the requests

Open `/Inventory` and inspect the Network panel. The second page sends `start=3` and `length=3`. Search for **Delta**. The response should contain one row, `recordsTotal: 6`, `recordsFiltered: 1` and the request's `draw` value.

After a successful create or edit, `ajax.reload(null, false)` preserves the page. After deleting the last row on a page, use `ajax.reload()` to start at the first page. For a summary chart, compute totals from the same filtered server query before paging. See the [local editor](stock.md) for the client-side workflow and the [sample MVC view](https://github.com/ekondur/RazorKit/blob/main/test/Web/Views/DataTables/ServerSide.cshtml) for more table options.
