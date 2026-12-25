---
description: Install RazorKit in ASP.NET Core MVC or MVC 5 and run your first Razor helper.
---

# Quickstart

RazorKit turns C# builder calls into HTML and JavaScript. Install a NuGet package in the MVC project that renders your view and load the matching library in the browser.

## Choose a helper

| I want to… | Package | Browser setup |
| --- | --- | --- |
| Search and page through records | [RazorKit.DataTables](../datatables/index.md#live-example) | [jQuery and DataTables](../datatables/index.md#setup) |
| Compare values visually | [RazorKit.ChartJs](../chartjs/index.md#live-example) | [Chart.js](../chartjs/index.md#setup) |
| Confirm an action or show a toast | [RazorKit.SweetAlert2](../sweetalert2/index.md#live-example) | [SweetAlert2](../sweetalert2/index.md#setup) |
| Search options and bind a selection | [RazorKit.TomSelect](../tomselect/index.md#live-example) | [Tom Select](../tomselect/index.md#installation) |

## Install packages

For the first button below, run just the SweetAlert2 command. For the [inventory dashboard](dashboard.md), run all four.

=== "ASP.NET Core MVC"

    From the directory containing the web project targeting .NET 8 or .NET 10, run

    ```bash
    dotnet add package RazorKit.SweetAlert2 --version {{version:razorkit}}
    dotnet add package RazorKit.DataTables --version {{version:razorkit}}
    dotnet add package RazorKit.ChartJs --version {{version:razorkit}}
    dotnet add package RazorKit.TomSelect --version {{version:razorkit}}
    ```

=== "MVC 5"

    In Visual Studio, select the .NET Framework 4.8 web project in the Package Manager Console and run

    ```powershell
    Install-Package RazorKit.SweetAlert2 -Version {{version:razorkit}}
    Install-Package RazorKit.DataTables -Version {{version:razorkit}}
    Install-Package RazorKit.ChartJs -Version {{version:razorkit}}
    Install-Package RazorKit.TomSelect -Version {{version:razorkit}}
    ```

## Load browser assets { #layout }

In `Views/Shared/_Layout.cshtml`, add the relevant tags inside `<head>` after `<meta charset="utf-8">` and before the view's inline scripts run. These examples use Razor's `@@` escape for a literal `@` in a URL. For local files see the [sample layout](https://github.com/ekondur/RazorKit/blob/main/test/Web/Views/Shared/_Layout.cshtml).

=== "First button"

    ```cshtml
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@@{{version:sweetalert2}}"></script>
    ```

=== "Full dashboard"

    ```cshtml
    <link rel="stylesheet" href="https://cdn.datatables.net/{{version:datatables}}/css/dataTables.dataTables.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@@{{version:tomselect}}/dist/css/tom-select.default.min.css" />
    <script src="https://code.jquery.com/jquery-{{version:jquery}}.min.js"></script>
    <script src="https://cdn.datatables.net/{{version:datatables}}/js/dataTables.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js@@{{version:chartjs}}/dist/chart.umd.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/tom-select@@{{version:tomselect}}/dist/js/tom-select.complete.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@@{{version:sweetalert2}}"></script>
    ```

!!! tip "Check the layout footer"
    MVC templates often load jQuery near the end of the body. Move that include above DataTables and keep only one copy. A deferred library can run after an inline helper script even if the library tag appears first.

## Render a button

Paste this into a view such as `Views/Home/Index.cshtml`. Open the corresponding action and click **Test alert**. A dialog should display **RazorKit is ready**.

```cshtml
@using RazorKit
@{
    var welcome = Html.Swal().Title("RazorKit is ready").Icon("success");
}
<button type="button" id="testAlert">Test alert</button>
<script>
    document.getElementById("testAlert").onclick = () => {
        @welcome.Fire()
    };
</script>
```

If the dialog opens, continue to the [inventory dashboard](dashboard.md). If the button does nothing, check the [browser diagnostics](troubleshooting.md).
