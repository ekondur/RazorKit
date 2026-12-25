"""Keep the install examples and live charts on the versions tested by RazorKit."""
import re
from pathlib import Path
from xml.etree import ElementTree

from mkdocs.exceptions import PluginError
from mkdocs.structure.files import File
from mkdocs.utils import get_relative_url

ROOT = Path(__file__).resolve().parents[2]
VENDOR = ROOT / "test/Web/wwwroot/vendor"
CHART = "assets/vendor/chart.umd.min.js"


def on_files(files, config):
    script = (VENDOR / "chart.umd.min.js").read_bytes()
    version = config.extra["libraries"]["chartjs"]
    if f"Chart.js v{version}\n".encode() not in script[:120].replace(b"\r\n", b"\n"):
        raise PluginError("Update extra.libraries.chartjs to match the test app")
    files.append(File.generated(config, CHART, content=script))
    files.append(File.generated(config, "assets/vendor/THIRD-PARTY-NOTICES.txt",
                                content=(VENDOR / "THIRD-PARTY-NOTICES.txt").read_bytes()))


def on_page_markdown(markdown, page, config, files):
    versions = dict(config.extra["libraries"])
    versions["razorkit"] = ElementTree.parse(ROOT / "Directory.Build.props").findtext(".//Version")
    markdown = re.sub(r"\{\{version:(\w+)\}\}", lambda match: versions[match[1]], markdown)
    # Load the local UMD bundle before the inline examples, only on demo pages.
    url = get_relative_url(CHART, page.url)
    return markdown.replace("<!-- chartjs-runtime -->", f'<script src="{url}"></script>')
