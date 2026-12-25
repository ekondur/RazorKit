---
description: Diagnose missing browser libraries, blank charts, Ajax errors, duplicate controls and MVC binding problems.
---

# Troubleshooting

Open the browser console, reload the page and start with the first error. Run these checks after the page loads. Each expression should return `true` for a library you use.

```javascript
typeof window.jQuery?.fn?.DataTable === "function"
typeof window.Chart === "function"
typeof window.Swal?.fire === "function"
typeof window.TomSelect === "function"
```

If a check fails, inspect the script response in the Network panel. A login page can return HTTP 200 with HTML instead of JavaScript. Check the [layout order](index.md#layout) if a check passes but the first inline script still failed.

??? question "The compiler cannot find Html.Chart, Html.DataTable, Html.Swal or Html.TomSelect"
    Check that the package is installed in the project compiling the view. Add `@using RazorKit` to that view. In ASP.NET Core MVC, shared imports can go in `Views/_ViewImports.cshtml`. Rebuild the web project.

## DataTables { #datatables }

??? question "DataTable is not a function"
    Inspect the page source for duplicate jQuery includes, including bundles in the footer. Keep one jQuery instance, load DataTables next and put [extensions](../datatables/index.md#optional-dependencies) after it.

??? question "Requested unknown parameter or an empty Ajax table"
    Compare the first JSON row with the generated `columns[].data` names, including case. For example, `Name` and `name` are different keys. Check the [naming strategy](../datatables/datasource.md#naming) and the serializer together. For server-side requests verify `draw`, `recordsTotal`, `recordsFiltered` and `data` in the response.

## Chart.js { #chartjs }

??? question "Canvas is already in use"
    Give each [chart](../chartjs/index.md#usage) a unique ID. If a partial replaces a chart, call `Chart.getChart("sales")?.destroy()` before reusing its canvas. For a data change, edit the existing dataset and call `chart.update()`.

??? question "A chart in a hidden tab is blank"
    Inspect the parent size after showing the tab. Give the canvas a dedicated, relatively positioned container with a nonzero width. Call `Chart.getChart("sales")?.resize()` when the tab becomes visible. Substitute your canvas ID for `sales`.

## SweetAlert2 { #sweetalert2 }

??? question "The dialog closes immediately or the form posts on cancel"
    Use a button with `type="button"` to open the dialog. Await `Swal.fire(...)` and submit the form only if `result.isConfirmed` is true. See the [draft example](../sweetalert2/index.md#live-example). Keep authorization and antiforgery checks on the server.

## Tom Select { #tomselect }

??? question "Remote search returns results but labels are empty"
    Inspect the response envelope. For `{"results":[{"id":"42","name":"Ada"}]}`, set `ResultsField("results")`, `ValueField("id")` and `LabelField("name")`. Supply the selected record in [initial options](../tomselect/remote-data.md) when editing an existing item.

??? question "A plugin cannot be found or a selected value is missing from the form"
    Load the [complete bundle](../tomselect/index.md#installation) for bundled plugins. Inspect the underlying select's name and the submitted form data. For multiple values use a collection property and a [model-bound control](../tomselect/index.md#model-bound-controls).
