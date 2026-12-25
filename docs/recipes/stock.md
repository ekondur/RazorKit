---
description: Create, edit and delete local DataTables rows and recompute Chart.js totals with Tom Select and SweetAlert2.
---

# Stock editor

This extends the [inventory dashboard](../guides/dashboard.md). Load [all four libraries](../guides/index.md#layout) and copy the Razor tab into a new view. The editor keeps changes in memory until you reload.

1. Add **Maple** with **5** units in **Office**. The total rises from 75 to 80.
2. Choose Maple under **Record**, change its group to Travel and save. Watch the two bars change.
3. Delete Maple. Cancel once to keep it, then confirm to return to the original total.

Use letters, numbers and spaces in product names. The record list includes every product. Table searches and category filters affect the chart and can hide a saved row.

<!-- demo:dashboard-editor -->

## Update the chart after each edit { #chart }

DataTables stores local rows across pages. Each edit ends with `draw(false)`, which recomputes filtering and ordering and keeps the current page where possible. The dashboard listens for `draw` and uses all matching rows to rebuild the chart, including zeroes for categories that no longer have products.

```javascript
chart.data.datasets[0].data = values;
chart.update("none");
```

Reuse the existing chart. The argument `"none"` skips animation during frequent changes. When adding a new category, update the chart labels, filter options and group field together.

## Save changes on a server

Use stable product IDs for persistence. DataTables row indexes are temporary. Send each change to an authorized action, validate the fields on the server and use a concurrency token to detect conflicting edits. Render untrusted names as text. After a successful write, [reload the Ajax table](server.md) and apply the returned totals.
