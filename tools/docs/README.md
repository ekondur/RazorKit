# Documentation checks

Run from the repository root using Python 3.12 in a virtual environment and Node.js on the path.

```sh
python -m pip install -r requirements-docs.txt
python -m mkdocs build --strict
python tools/docs/check.py
python -m mkdocs serve
```

The build reads the shared package version from `Directory.Build.props`. Set browser library versions in `extra.libraries` in `mkdocs.yml`. Use `{{version:chartjs}}` or the corresponding library key in Markdown. The hook copies the test application's browser assets and license notices into the site and checks the Chart.js bundle version.

## Live examples

Add matching `.html`, `.js` and `.cshtml` files to `includes/demos`. Start each name with its bundle key (`table`, `chart`, `alert` or `select`). Use unique element IDs across examples on the same page.

Use `<!-- demo:table-filter -->` for Preview, Razor, HTML and JavaScript tabs or `<!-- preview:table-filter -->` for the interactive example alone. The hook loads dependencies once per page and runs the JavaScript shown in the tab. Use sample data and keep all actions local to the page.

Put chart initializers in `includes/charts`. Include the same snippet in the demo and its JavaScript tab. Place `<!-- chartjs-runtime -->` before the first demo on each page. Keep executable script blocks outside Markdown tabs.

The dashboard loads all four bundles. Its Razor and JavaScript tabs share `includes/demos/connect.js` through nested snippets. Keep the table column indexes in sync with the stock example.

## Browser checks

After building the site, run these commands in the same virtual environment.

```sh
python -m pip install -r tools/docs/requirements-browser.txt
python -m playwright install --only-shell chromium
python tools/docs/browser.py
```

Set `CHROMIUM_PATH` to use an existing Chromium executable instead of installing one. The tests serve generated files through Playwright under the Pages URL prefix, block external requests and run without a separate web server. Pass the build directory as the first argument if it differs from `site`.

The Documentation workflow checks pull requests. A successful main build publishes its artifact to GitHub Pages using GitHub Actions as the Pages source. To republish, run the workflow manually on main.
