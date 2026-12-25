---
description: Look up public RazorKit builder methods and MVC extension signatures by package.
---

# API reference

Find a method by its C# name, parameter type or declaring builder. Each package page lists the public methods declared in its builders and extension files for RazorKit **{{version:razorkit}}**.

| Package | Entry point | Example lookup |
| --- | --- | --- |
| [DataTables](datatables.md) | `Html.DataTable<T>()` | [Local and remote data sources](datatables.md#datatablebuilder-datasource) |
| [Chart.js](chartjs.md) | `Html.Chart("sales")` | [Line dataset values](chartjs.md#linedatasetbuilder-data) |
| [SweetAlert2](sweetalert2.md) | `Html.Swal()` | [Confirmation button text](sweetalert2.md#swalbuilder-confirmbuttontext) |
| [Tom Select](tomselect.md) | `Html.TomSelect("tags")` | [Model binding](tomselect.md#rkhelperextensions-tomselectfor) |

## Read a signature

For example, `DatatableBuilder<T> Columns(Action<ColumnBuilder<T>> action)` takes a callback. Configure the fields inside the callback, then continue chaining methods on the returned table builder.

```cshtml
@using RazorKit
@(Html.DataTable<Person>()
    .Columns(columns => columns.Field(person => person.Name))
    .PageLength(10)
    .Render())
```

This assumes a `Person` model with a `Name` property. See [local data](../datatables/datasource.md#local-data) to populate the table.

- Use the filter on a package page to narrow the list. Multiple words must all match. Press Escape to clear the filter.
- Follow **#** to link to all overloads of a method. **Source** opens the declaration on GitHub.
- Extensions show the receiver as the first parameter marked `this`. Omit it when calling the method on an object.
- Signatures use the ASP.NET Core branch of the source. MVC 5 uses `HtmlHelper` and `MvcHtmlString` in place of `IHtmlHelper` and `IHtmlContent`. Tom Select uses the alias `HtmlResult` for the corresponding HTML return type.
- Inherited methods appear under the base builder. Follow the inheritance links to see shared options.

For a working view, start with the [quickstart](../guides/index.md) or [inventory dashboard](../guides/dashboard.md).
