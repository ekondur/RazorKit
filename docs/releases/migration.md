---
description: Check DataTables paging and filters and Chart.js rendering when upgrading RazorKit.
---

# Migration guide

Upgrade the RazorKit packages your project uses together. If you skip a release, apply the checks below in order. The browser libraries are installed separately. Compare your [layout](../guides/index.md#layout) with the [tested versions](../index.md#compatibility).

## 2.1.1 to 2.1.2

| Previous assumption | Required check |
| --- | --- |
| A page length of zero returns every record | Use a positive page size for normal queries. Use `-1` only for bounded, authorized result sets. |
| A zero draw counter skips paging | Test the first request with the actual page size. A positive length still limits rows. |
| Invalid comparisons are ignored | Validate filter input before querying. Invalid values match no rows. |

Test negative offsets and lengths below `-1` at the controller boundary. The [server-side recipe](../recipes/server.md) rejects out-of-range requests before calling `ToDataResult`.

## 2.1.2 to 2.2.0

Existing scalar filters still use `Value`. For a range or set, pass each bound or member separately in `Values`. Test both ends of an inclusive range and a nullable field.

[Interactive filters](../datatables/filters.md#interactive-column-filters) are optional. If you enable them, check that clearing a selection removes the interactive search and preserves static filters. Verify the same records appear with local rows and server-side queries.

## 2.2.0 to 2.2.1

[Chart defaults](../chartjs/index.md#chart-defaults-in-221) can change legend behavior and sizing. Check these cases after removing any workarounds.

- **Horizontal bars** — Hover a category and verify the tooltip reports its value. Check named scales and any explicit `IndexAxis` settings.
- **Pie and doughnut charts** — Toggle a category in the legend and verify the chart fits its container.
- **Mixed datasets** — Set the root type explicitly if your configuration depends on a particular default.
- **Callback expressions** — Move trusted functions to a separate script and reference them by name. Literal closing script tags in executable expressions are rejected.

## Verify the upgrade

Build every target framework your app supports. Run the affected views with the same browser assets used in production. Check the console and Ajax responses, then compare the behavior with the [release notes](index.md). Keep the previous package and asset versions available for rollback.
