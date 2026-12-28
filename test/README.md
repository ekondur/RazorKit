# RazorKit test application and tests

All interactive examples share one ASP.NET Core web project. The solution builds with the .NET SDK without a separate Node.js or npm installation.

```powershell
dotnet run --project test/Web --launch-profile http
```

Open http://localhost:5161. The home page links to DataTables, Chart.js, SweetAlert2 and Tom Select. The web project serves the checked-in scripts, styles and fonts from `wwwroot/lib` and `wwwroot/vendor`. See [third-party notices](Web/wwwroot/vendor/THIRD-PARTY-NOTICES.txt) for package versions and licenses. Browser tests block requests outside the application origin.

## Unit tests

On Windows with the .NET 10 SDK, .NET 8 runtime and .NET Framework 4.8:

```powershell
dotnet test test/TomSelect.UnitTests -p:GeneratePackageOnBuild=false
dotnet test test/ChartJs.UnitTests -p:GeneratePackageOnBuild=false
dotnet test test/SweetAlert2.UnitTests -p:GeneratePackageOnBuild=false
dotnet test test/DataTables.UnitTests -p:GeneratePackageOnBuild=false
```

Both projects target net48, net8.0 and net10.0. On other platforms, select a supported framework with `-f net8.0` or `-f net10.0`.

## Browser tests

```powershell
dotnet build test/UiTests -p:GeneratePackageOnBuild=false
pwsh test/UiTests/bin/Debug/net8.0/playwright.ps1 install chromium firefox
dotnet test test/UiTests --no-build
```

No separately started web server is needed. The fixture starts the shared web app on a dynamic loopback port and shuts it down afterward. Each test gets a fresh browser context.

To use an installed Chrome instead of downloading Chromium:

```powershell
$env:PLAYWRIGHT_CHANNEL = 'chrome'
dotnet test test/UiTests --no-build
```

For Firefox, remove `PLAYWRIGHT_CHANNEL` and set `PLAYWRIGHT_BROWSER=firefox`. `RAZORKIT_TEST_URL` optionally points to an already running instance. Browser traces are saved under `artifacts/playwright`; the examples screenshot is `artifacts/tom-select.png`. Open a trace with the generated `playwright.ps1 show-trace <path>` command.

The CI workflow runs unit tests on all three frameworks and browser tests in Chromium and Firefox. UI tests cover navigation, initialization, keyboard selection, scalar/collection/nested binding, ModelState and validation, tags, grouping, disabled controls, custom rendering and escaping, search, limits, remote GET/POST, errors, virtual scrolling, plugins and a mobile viewport.

### DataTables scenarios

Open **DataTables → Explore DataTables examples** in the web app or go to `/DataTables`. The combined example remains at `/Home/DataTables`. The individual pages use a fixed set of eight products.

| Route | What to check |
| --- | --- |
| `/DataTables/ServerSide` | Search with Enter, Shift-click multiple headers, change page size and navigate to the last page. The UI test also simulates one failed request and retries against the real server. |
| `/DataTables/LocalData` | Filter two tables independently and check the empty state of a third. |
| `/DataTables/Filtering` | Combine a strict decimal price range with global search. |
| `/DataTables/ColumnFilters` | Combine column filters and Tom Select on local and remote rows. Clear the controls and verify the fixed server price range remains active. |
| `/DataTables/Localization` | Search for İzmir and Şile and check the Turkish labels. |
| `/DataTables/Commands` | Inspect a filtered row and use its menu. |
| `/DataTables/Extensions` | Hide a column and drag a header to reorder it. |
| `/DataTables/Export` | Download CSV, Excel and PDF files from local data. |

After building and installing Chromium as above, run only the DataTables tests. Set `PLAYWRIGHT_HEADED` to see the browser on a machine with a desktop.

```powershell
$env:PLAYWRIGHT_HEADED = '1'
dotnet test test/UiTests --no-build --filter "FullyQualifiedName~RazorKit.UiTests.DataTables"
Remove-Item Env:PLAYWRIGHT_HEADED
```

The default is headless. The tests save Playwright traces, desktop and mobile screenshots, and downloaded files in `artifacts/playwright/<browser>/`. To inspect a recent trace in PowerShell, run

```powershell
$trace = Get-ChildItem artifacts/playwright/chromium/*.zip | Sort-Object LastWriteTime -Descending | Select-Object -First 1
pwsh test/UiTests/bin/Debug/net8.0/playwright.ps1 show-trace $trace.FullName
```
