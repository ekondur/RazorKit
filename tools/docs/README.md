# Documentation checks

Run from the repository root using Python 3.12 in a virtual environment and Node.js on the path.

```sh
python -m pip install -r requirements-docs.txt
python -m mkdocs build --strict
python tools/docs/check.py
python -m mkdocs serve
```

The build reads the shared package version from `Directory.Build.props`. Set browser library versions in `extra.libraries` in `mkdocs.yml`. Use `{{version:chartjs}}` or the corresponding library key in Markdown. The hook copies the test application's Chart.js bundle and license notices into the site and checks the bundle version.

Put chart initializers in `includes/charts`. Include the same snippet in the demo and its JavaScript tab. Place `<!-- chartjs-runtime -->` before the first demo on each page. Keep executable script blocks outside Markdown tabs.

The Documentation workflow checks pull requests. A successful main build publishes its artifact to GitHub Pages using GitHub Actions as the Pages source. To republish, run the workflow manually on main.
