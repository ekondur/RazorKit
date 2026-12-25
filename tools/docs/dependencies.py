"""Build live previews from the same assets and snippets as their code tabs."""
import json
import re
from html import escape
from pathlib import Path
from textwrap import indent
from xml.etree import ElementTree

from mkdocs.exceptions import PluginError
from mkdocs.structure.files import File
from mkdocs.utils import get_relative_url

ROOT = Path(__file__).resolve().parents[2]
WEB = ROOT / "test/Web/wwwroot"
DEMOS = ROOT / "includes/demos"
BUNDLES = {
    "chart": ["vendor/chart.umd.min.js", "javascripts/charts.js"],
    "table": ["lib/jquery/dist/jquery.min.js", "vendor/dataTables.dataTables.min.css",
              "vendor/dataTables.min.js"],
    "select": ["lib/tom-select/tom-select.default.min.css", "lib/tom-select/tom-select.complete.min.js"],
    "alert": ["vendor/sweetalert2.all.min.js"],
}
LICENSES = ["vendor/THIRD-PARTY-NOTICES.txt", "lib/jquery/LICENSE.txt", "lib/tom-select/LICENSE"]


def on_files(files, config):
    assets = {path for paths in BUNDLES.values() for path in paths if not path.startswith("javascripts/")}
    for path in sorted(assets.union(LICENSES)):
        content = (WEB / path).read_bytes()
        if path == "vendor/chart.umd.min.js":
            version = config.extra["libraries"]["chartjs"]
            if f"Chart.js v{version}\n".encode() not in content[:120].replace(b"\r\n", b"\n"):
                raise PluginError("Update extra.libraries.chartjs to match the test app")
        files.append(File.generated(config, "assets/" + path, content=content))


def urls(bundle, page):
    return [get_relative_url(path if path.startswith("javascripts/") else "assets/" + path, page.url)
            for path in BUNDLES[bundle]]


def runtime(bundle, page):
    tags = []
    for url in urls(bundle, page):
        if url.endswith(".css"):
            tags.append(f'<link rel="stylesheet" href="{url}">')
        else:
            tags.append(f'<script defer src="{url}"></script>')
    return "\n".join(tags)


def on_page_markdown(markdown, page, config, files):
    versions = dict(config.extra["libraries"])
    versions["razorkit"] = ElementTree.parse(ROOT / "Directory.Build.props").findtext(".//Version")
    markdown = re.sub(r"\{\{version:(\w+)\}\}", lambda match: versions[match[1]], markdown)
    # Existing chart guides initialize their charts inline.
    if "<!-- chartjs-runtime -->" in markdown:
        markdown = markdown.replace("<!-- chartjs-runtime -->", runtime("chart", page))
        markdown = re.sub(r'<script>(?=\s*--8<-- "charts/)', '<script type="module">', markdown)
    bundles = {}
    scripts = []
    if "<!-- playground -->" in markdown:
        markdown = markdown.replace("<!-- playground -->", (DEMOS / "playground.html").read_text(encoding="utf-8"))
        packages = {"datatables": "table", "chartjs": "chart", "sweetalert2": "alert", "tomselect": "select"}
        assets = escape(json.dumps({key: urls(bundle, page) for key, bundle in packages.items()}))
        url = get_relative_url("javascripts/playground.js", page.url)
        scripts.append(f'<script defer data-assets="{assets}" src="{url}"></script>')

    def demo(match):
        mode, name = match.groups()
        bundle = name.split("-")[0]
        for key in (BUNDLES if bundle == "dashboard" else [bundle]):
            bundles[key] = runtime(key, page)
        markup = (DEMOS / f"{name}.html").read_text(encoding="utf-8").strip()
        scripts.append(f'<script type="module" data-rk-demo="{name}">\n--8<-- "demos/{name}.js"\n</script>')
        preview = f'<div class="rk-demo rk-{bundle}">\n{markup}\n</div>'
        if mode == "preview":
            return preview
        tabs = ['=== "Preview"\n\n' + indent(preview, "    ")]
        for label, suffix, lang in [("Razor", "cshtml", "cshtml"), ("HTML", "html", "html"),
                                    ("JavaScript", "js", "javascript")]:
            tabs.append(f'=== "{label}"\n\n    ```{lang}\n    --8<-- "demos/{name}.{suffix}"\n    ```')
        return "\n\n".join(tabs)

    markdown = re.sub(r"<!-- (preview|demo):([a-z-]+) -->", demo, markdown)
    return "\n\n".join([markdown, *bundles.values(), *scripts])
