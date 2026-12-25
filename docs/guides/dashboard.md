---
description: Filter DataTables with Tom Select, update Chart.js totals and confirm a reset with SweetAlert2.
---

# Build an inventory dashboard

Use one table as the source for a category filter, a stock chart and a live count. The six products are local to this page. Start with the [MVC quickstart](index.md) to load all four helpers.

## Try the workflow

1. Move to page two. The total stays at **75 units** across all six products.
2. Select **Travel**. Breeze and Delta have **19 units** together.
3. Search for **Delta** in the table. Only **12 units** remain.
4. Choose **Clear filters** and cancel to keep the result. Confirm to restore all six products.

<!-- demo:dashboard -->

## Use it in your project

=== "Razor view"

    Copy the **Razor** tab into an MVC view after following the [layout instructions](index.md#layout). The helpers generate their own elements and initialization scripts. The last script connects them.

=== "Plain HTML"

    Use a UTF-8 document and load the same browser assets (use a single `@` in plain HTML URLs). Then copy the **HTML** tab into the body and put the **JavaScript** tab in a script directly below it, before the closing body tag. This path runs without a .NET server.

## How the controls stay in sync

- **Tom Select** exposes the selected value in `items[0]`. An empty string clears the [category search](../datatables/filters.md). The numeric column indexes are zero-based. Update them if you reorder the source columns.
- **DataTables** fires `draw` after searching, ordering or paging. `rows({search: "applied"})` includes matches across pages. Call `refresh()` once because the initial draw has already happened.
- **Chart.js** reuses the [bar chart](../chartjs/datasets/bar.md). Starting each group at zero clears old bars even when a search returns no rows. Keep the category options and chart labels in sync when adding products.
- **SweetAlert2** returns a [confirmation result](../sweetalert2/index.md#live-example). Only confirmation clears the selection. The silent `clear(true)` avoids an extra draw while the two searches reset.

!!! warning "Server-side paging"
    With [server-side processing](../datatables/datasource.md#server-side-requests), the browser only has one page of rows. Calculate totals on the server after applying authorization and search filters and before paging. Return the totals with the rows and use the response for the current draw to update the chart.
