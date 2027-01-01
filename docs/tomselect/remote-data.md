---
description: Load Tom Select options over HTTP with RazorKit. Map response fields, throttle searches and handle errors and pagination.
icon: material/cloud-download-outline
---

# Remote data

```cshtml
@using RazorKit
@using RazorKit.TomSelect

@(Html.TomSelectFor(m => m.PersonId)
    .ValueField("id").LabelField("name").SearchField("name")
    .Options(Model.SelectedPeople)
    .DataSource(ds => ds
        .Url(Url.Action("Search", "People"))
        .QueryParameter("q")
        .ResultsField("results")
        .MinimumQueryLength(2))
    .LoadThrottle(300)
    .Render())
```

The GET endpoint receives `q` and returns `{ "results": [{ "id": "42", "name": "Ada" }] }`. Omit `ResultsField` for a top-level array. Dotted paths such as `data.items` and optional `OptgroupsField("data.groups")` support response envelopes. `Transform("function(data, query) { ... }")` can adapt another response shape before extracting these arrays.

Provide initial selected records in `Options` so their labels appear before searching. If an initial selection has no matching option, the helper renders the value as a fallback label. Option names/casing must match the configured value and label fields.

The [sample controller](https://github.com/ekondur/RazorKit/blob/main/test/Web/Controllers/TomSelectController.cs) includes GET, POST and paged search actions. Adapt the action and controller names to your routes.

## Request options

Import `@using RazorKit.TomSelect` for `JavaScript`. The example assumes that the view has already obtained an antiforgery token.


```csharp
.DataSource(ds => ds
    .Url("/People/Search")
    .Method("POST")
    .QueryParameter("query")
    .Parameter("department", new JavaScript("document.getElementById('Department').value"))
    .Header("RequestVerificationToken", antiforgeryToken)
    .Credentials("same-origin")
    .ResultsField("results")
    .OnError("function(error, query) { console.error(error); }"))
```

GET adds URL-encoded query parameters while preserving the URL's existing parameters. POST sends JSON with `Content-Type: application/json`. `Parameter` adds JSON values or explicit trusted expressions evaluated on every request. `Header` accepts static header values; `Credentials` supports `omit`, `same-origin` and `include`. Configure your server's antiforgery header and request model accordingly.

Network failures, unsuccessful HTTP responses and malformed option/group arrays release Tom Select's loading state by calling its completion callback, then invoke the optional error handler. The handler receives the error and query, with the control as `this`.

## Virtual scrolling with GET

```csharp
.Plugins(p => p.VirtualScroll())
.DataSource(d => d.Url("/products").ResultsField("items").NextUrlField("links.next"))
```

Return an envelope such as `{"items":[{"value":"1","text":"Tea"}],"links":{"next":"/products?page=2"}}`. Set the next link to null on the last page. Use root-relative links or absolute URLs on the initial endpoint’s origin. Each request includes the search term and configured parameters. NextUrlField enables the virtual scroll plugin automatically and preserves explicit plugin settings. Load the complete Tom Select bundle.

## Custom loading and pagination

`Load`, `ShouldLoad`, `FirstUrl` and `ShouldLoadMore` accept trusted functions. They let you implement custom transports, cancellation, dependent selects and [virtual scrolling](https://tom-select.js.org/plugins/virtual_scroll/). `DataSource` uses ordinary GET/POST loading by default; later `Load`/`ShouldLoad` calls override its generated callbacks.

```csharp
.Plugins(p => p.VirtualScroll())
.FirstUrl("function(query) { return '/People/Search?q=' + encodeURIComponent(query); }")
.Load(@"function(query, callback) {
    var self = this;
    fetch(self.getUrl(query))
        .then(function(response) {
            if (!response.ok) throw new Error(response.status);
            return response.json();
        })
        .then(function(data) {
            self.setNextUrl(query, data.next);
            callback(data.results);
        }, function() { callback(); });
}")
```

The paged endpoint returns a next-page URL or `null`. Set the next URL before calling the completion callback. The shared test application contains a working 80-person paged endpoint and a scroll test.

## Request cancellation and caching

```csharp
.DataSource(d => d.Url("/Async/Search")
    .CancelPrevious().Timeout(3000).Cache(30000).OnError("searchFailed"))
```

Durations are positive milliseconds. When a new load begins, `CancelPrevious()` aborts the preceding request and ignores its result. Cancellations are silent. Timeouts release the loading indicator and call the error handler with the error and query.

`Cache()` stores up to 50 successful GET responses per control using the complete request URL, including query parameters and page links. Include dependent field values in the request parameters. Cached responses run through the transform again. The cache lifetime applies to responses, not to selected items or options already held by Tom Select.
