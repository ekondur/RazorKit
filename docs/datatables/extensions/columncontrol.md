---
description: Add sorting menus and per-column controls to a RazorKit table using the DataTables ColumnControl extension.
---

# ColumnControl

Load the [ColumnControl extension](https://datatables.net/extensions/columncontrol/) after DataTables and include both stylesheets. The MVC example at `/Home/Release23` uses DataTables 2.3.7 and ColumnControl 1.2.1.

Apply a default to the whole table and override it for a field.

```csharp
.ColumnControl("order")
.Columns(c => {
    c.Field(row => row.Name)
        .ColumnControl(0, new[] { "order" }, "orderAsc", "orderDesc");
    c.Field(row => row.Price);
})
```

The first argument of the targeted overload selects a zero-based header row. The array lists visible controls. Additional names form a dropdown. Use upstream action names. RazorKit passes them through to support custom controls.
