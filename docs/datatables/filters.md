---
description: Build text, range, enum and Tom Select column filters for DataTables and combine them with static query filters.
icon: material/filter-outline
search:
  boost: 2
---

# Filters

## Try a column search

Choose a department and search for a name. Select All departments and empty the search field to reset the table. This local example uses the DataTables column search API. The built-in RazorKit filters below generate the controls for you.

<!-- demo:table-filter -->

## Interactive column filters

[Added in 2.2.0](../releases/index.md#v2-2-0){ .rk-version-badge }

See the [ColumnFilters example](https://github.com/ekondur/RazorKit/blob/main/test/Web/Views/DataTables/ColumnFilters.cshtml) for local and server-side tables.

Starting in 2.2.0, call `Filter` after `Field` to add a control above a DataTables 2 table. The controls are scoped to that table. You can use the same column configuration with local objects and server-side processing.

```csharp
@(Html.DataTable<Product>()
    .Columns(c => c
        .Field(x => x.Name).Filter(f => f.Text())
        .Field(x => x.Price).Filter(f => f.NumberRange())
        .Field(x => x.Listed).Filter(f => f.DateRange())
        .Field(x => x.Available).Filter(f => f.Boolean())
        .Field(x => x.Shipping).Filter(f => f.Enum<Shipping>())
        .Field(x => x.Category).Filter(f => f.MultiSelect("Office", "Travel")))
    .SearchDelay(250)
    .ClearFiltersText("Reset filters")
    .DataSource(ds => ds.URL(Url.Action("Rows")).Method("POST"))
    .ServerSide(true)
    .Render())
```

In the controller, bind a `DataRequest` and return `Json(query.ToDataResult(request))`. For local data, replace the data source and server-side calls with `.DataSource(Model)`. Keep searching enabled for local filtering. Local rows should use JSON numbers for prices and enums, booleans for flags and ISO dates for date fields.

- Text matches a substring. Local comparisons are case-sensitive. Database comparisons follow the provider's collation.
- Either range endpoint can be empty. Both endpoints are inclusive. The date picker includes timestamps throughout the last day.
- Multi-select matches any selected value. All active columns must match.
- Text, number and date inputs wait 300 ms by default. `SearchDelay` changes this delay and the DataTables global search delay. Selects apply immediately.
- **Clear all filters** resets interactive controls and global and column searches. Static request filters remain in place.

Style the generated controls with `.rk-column-filters`. The test web project demonstrates both modes at `/DataTables/ColumnFilters`.

## RazorKit.TomSelect

Load Tom Select's script and stylesheet, then render the select before the table. Pass its element ID without a hash. Each option value must match the raw field value.

```csharp
@using RazorKit.TomSelect

@(Html.TomSelect("categories").Multiple()
    .Options(new[] {
        new { value = "Office", text = "Office supplies" },
        new { value = "Travel", text = "Travel accessories" }
    })
    .Plugins(p => p.RemoveButton()).Render())

@(Html.DataTable<Product>()
    .Columns(c => c.Field(x => x.Category).Filter(f => f.TomSelect("categories")))
    .DataSource(Model).Render())
```

## Static request filters

Each operator adds a condition to the Ajax request. Pass typed values so the builder can serialize them using invariant culture. Apply authorization rules directly to the server query because clients can modify request filters.

```csharp
.Filters(f =>
{
    f.Add(x => x.Price).Between(10.5m, 19.5m);
    f.Add(x => x.Category).In("Office", "Travel");
    f.Add(x => x.Id).NotIn(3, 7);
    f.Add(x => x.DeletedAt).IsNull();
})
```

| Operator | Result |
| --- | --- |
| `Equal(value)`, `NotEqual(value)` | Compare a single value |
| `GreaterThan(value)`, `LessThan(value)` | Exclude the boundary |
| `GreaterThanOrEqual(value)`, `LessThanOrEqual(value)` | Include the boundary |
| `Contains(text)`, `StartsWith(text)`, `EndsWith(text)` | Match part of a string |
| `Between(lower, upper)` | Include both exact bounds |
| `In(values)`, `NotIn(values)` | Include or exclude a nonempty set |
| `IsNull()` | Match a null reference or nullable value |

When building a `DataFilter` manually, use `Values` for sets and ranges and `Value` for scalar comparisons. Invalid ranges and malformed set members match no rows.

## Multiple conditions on one field

```csharp
.Filters(f => f.Add(x => x.Price).GreaterThan(10.5m).LessThan(19.5m))
```
