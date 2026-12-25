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

The Documentation workflow checks pull requests. A successful main build publishes its artifact to GitHub Pages using GitHub Actions as the Pages source. To republish, run the workflow manually on main.
