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

## API reference

The MkDocs hook in `tools/docs/reference.py` reads public C# methods from each package's `Builders` directory and top-level `*Extensions.cs` files. The pinned Tree-sitter grammar parses declarations without running the .NET build. Source links retain the original line numbers when the hook selects the `NETCOREAPP` branches. Other conditional directives need explicit support.

Edit the page introductions under `docs/api`. Method lists are generated on each build. Restart `mkdocs serve` or rebuild after changing C# files outside the docs directory. Link to a method group with the lowercase declaring class and method name, for example `api/chartjs.md#linedatasetbuilder-data`. Overloads share a target and partial declarations share a class heading.

## Playground and recipes

The `<!-- playground -->` marker loads the four local browser libraries, `includes/demos/playground.html` and `docs/javascripts/playground.js`. Package links accept `?package=datatables`, `chartjs`, `sweetalert2` or `tomselect`. Each renderer returns the Razor snippet for the options it previews. Keep values restricted to the configured choices, destroy the previous widget on redraw and use text content for generated code.

The stock editor extends the dashboard via nested snippets. The remote recipes read `docs/recipes/products.json` from the built site. The server-side example needs an ASP.NET Core MVC app. The browser checks exercise the generated site, not the MVC server.

## Versioned GitHub Pages build

The ordinary MkDocs build serves the current guides at their existing paths. To reproduce the Pages artifact, use a full Git checkout with release tags and an activated Python 3.12 environment. Run these steps from the repository root after installing the dependencies above.

```sh
git fetch origin --tags
python -m mkdocs build --strict
python tools/docs/versions.py
python tools/docs/check.py
python tools/docs/browser.py
```

The packaging step rebuilds stable `vX.Y.Z` tags reachable from HEAD starting at `v2.1.2`, the first release with a shared version in `Directory.Build.props`. It runs mike in a temporary Git repository, reads its `versions.json` and adds the selector to the generated pages. It never pushes an archive branch. Use a clean MkDocs build before each packaging run. The selector preserves the page path when possible and falls back to the selected version's home page. Archived content reflects the tagged sources, so features introduced by later documentation updates may be absent.

## Prepare a release

1. Update the shared package version and add `release-notes/X.Y.Z.md` before the stable tag. Start with level-three headings and include upgrade checks. Use absolute URLs so links work in both GitHub and the documentation. Add migration instructions to `docs/releases/migration.md`.
2. The changelog hook reads stable tags and their notes. When a file is absent, it generates a list of commits since the preceding stable tag. The first comparison starts at `v2.1.1`. To inspect an existing release locally, run `python tools/docs/releases.py v2.2.1 /tmp/release.md`.
3. After publishing a stable tag, the NuGet workflow uploads `release.md` as a workflow artifact for use in a GitHub release. GitHub release creation remains a separate step. A successful NuGet workflow triggers a fresh Pages build from the default branch. Prereleases have no archive entry or notes artifact.

The archive is tag-based. A tag remains eligible for later builds while reachable, even if its original package publication failed. Check the NuGet workflow before announcing a release.

## SEO, accessibility and performance

Give every new page a distinct English `description` in its front matter. The metadata hook renders a local 1200 × 630 PNG for each current page and writes Open Graph and Twitter metadata. The archive packager adds `noindex,follow` to archived pages. The link checker validates the current titles, descriptions, canonical URLs and image sizes.

After the versioned build, run the browser checks above and the following commands from the repository root with Node.js 24. Lighthouse CI uses a local Chrome installation. Use `CHROME_PATH` for a nonstandard executable location.

```sh
npm ci --prefix tools/docs --ignore-scripts --no-audit --no-fund
python tools/docs/accessibility.py
tools/docs/node_modules/.bin/lhci autorun --config=tools/docs/lighthouserc.cjs
```

The axe-core scan covers ten representative pages in both themes using WCAG 2.0 and 2.1 A/AA rules. It complements manual keyboard and screen reader reviews. Lighthouse runs three mobile audits each for Home and Playground. Accessibility or SEO scores below 95 fail the check. Performance below 85 produces a warning because runner speed varies. Download the `lighthouse-reports` artifact for details.

The External documentation links workflow uses lychee on the current site every Monday at 05:23 UTC or on manual dispatch. It excludes the site itself and generated GitHub source and edit URLs on main. Its results are independent of the Pages deployment.
