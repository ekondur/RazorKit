---
description: Bind local rows or an Ajax endpoint to DataTables and apply server-side filtering, ordering and paging with ToDataResult.
icon: material/database-cog
---

DataSource configuration:
```csharp
.DataSource(ds => ds
    .URL(Url.Action("GetDataResult"))
    .Method("POST"))
```

## URL
Set data source URL.
```csharp
.URL("/Home/GetAll")
```

## Method
Set Ajax Http method.
```csharp
.Method("POST")
```

## Data
=== "cshtml"
	Passing additional data to action and set the name of javascript function.
	```csharp
	.Data("addParam")
	```
	```javascript
	function addParam() {
	   return { param1: "test1", param2: true, param3: 5 };
	}
	```
=== "controller"
	Get parameters with object named "data".
	```csharp
	public JsonResult GetAll(DataRequest request, AddData data)
	{
		//
	}
	```

## Naming
Set naming convention strategy. If not set uses default.
```csharp
.Naming(Convention.CamelCase)
```


## Local data

Pass an object list to render the rows with the table. The last call to `DataSource` selects either local rows or Ajax.

```csharp
.Columns(c => c.Field(p => p.Name))
.DataSource(new object[] { new Person { Name = "Ada" } })
.Render()
```

## Server-side requests

[Updated in 2.1.2](../releases/index.md#v2-1-2){ .rk-version-badge }

`ToDataResult` applies explicit filters and column searches together with the global search, then sorts and pages the matches. The global term can match any searchable column. Null strings do not match text searches. An invalid filter value matches no rows.

- Use a nonnegative `Start` and `Length`, or `Length = -1` for all matches. Negative offsets and lengths below -1 throw `ArgumentOutOfRangeException`.
- A positive page size applies even when `Draw` is zero. An explicit zero length returns an empty page. Client-side Ajax calls can omit all paging fields.
- Invalid order entries are skipped. With no usable order, the first sortable model column is used when available. A column alias can use its `Data` property to identify the model field.
- Scope the query to records the user may access before calling `ToDataResult`. Project only the fields the client needs and enforce application-specific limits before running the query.
