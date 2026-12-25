"""Check generated local links, fragments and the inline scripts of live demos."""
from html.parser import HTMLParser
import json
from pathlib import Path
import subprocess
import sys
from urllib.parse import unquote, urljoin, urlsplit

from PIL import Image


class Page(HTMLParser):
    def __init__(self, path):
        super().__init__()
        self.links = []
        self.meta = {}
        self.canonical = None
        self.ids = set()
        self.scripts = []
        self.canvases = 0
        self.inline = False
        self.demo = False
        html = path.read_text(encoding="utf-8")
        if "{{version:" in html:
            raise ValueError(f"Unresolved version in {path}")
        self.feed(html)
        self.close()

    def handle_starttag(self, tag, attrs):
        attrs = dict(attrs)
        if "id" in attrs:
            self.ids.add(attrs["id"])
        if tag == "a" and "href" in attrs:
            self.links.append(attrs["href"])
        if tag == "meta":
            self.meta[attrs.get("property") or attrs.get("name")] = attrs.get("content")
        if tag == "link" and attrs.get("rel") == "canonical":
            self.canonical = attrs["href"]
        if "data-assets" in attrs:
            for paths in json.loads(attrs["data-assets"]).values():
                self.links.extend(paths)
        if tag == "canvas":
            self.canvases += 1
        if tag == "link" and attrs.get("rel") == "stylesheet":
            self.links.append(attrs["href"])
        if tag == "script":
            self.demo = "data-rk-demo" in attrs
            self.inline = "src" not in attrs
            if not self.inline:
                self.links.append(attrs["src"])

    def handle_endtag(self, tag):
        if tag == "script":
            self.inline = False

    def handle_data(self, data):
        if self.inline and (self.demo or "new Chart(" in data):
            self.scripts.append(data)


def check(root):
    pages = {}
    for path in root.rglob("index.html"):
        url = "/" + path.relative_to(root).as_posix().removesuffix("index.html")
        pages[url] = Page(path)

    errors = []
    manifest = root / "versions.json"
    archives = {v["version"] for v in json.loads(manifest.read_text())} if manifest.exists() else set()
    if "/" not in pages or not pages["/"].canonical:
        raise SystemExit("Missing documentation home page or canonical URL")
    base = pages["/"].canonical
    descriptions = set()
    titles = set()
    charts = 0
    for url, page in pages.items():
        meta = page.meta
        if url.split("/")[1] in archives:
            if "noindex" not in meta.get("robots", ""):
                errors.append(f"{url} missing archive noindex directive")
        else:
            desc = meta.get("description")
            if not desc or desc in descriptions or meta.get("og:description") != desc:
                errors.append(f"{url} missing, duplicate or inconsistent page description")
            descriptions.add(desc)
            title = meta.get("og:title")
            if not title or title in titles or meta.get("twitter:title") != title:
                errors.append(f"{url} missing, duplicate or inconsistent sharing title")
            titles.add(title)
            if page.canonical != urljoin(base, url.lstrip("/")) or meta.get("og:url") != page.canonical:
                errors.append(f"{url} invalid canonical URL or sharing metadata")
            card = meta.get("og:image", "")
            if not card.startswith(base + "assets/social/") or card != meta.get("twitter:image"):
                errors.append(f"{url} invalid sharing image URL")
            else:
                with Image.open(root / card.removeprefix(base)) as image:
                    if image.size != (1200, 630):
                        errors.append(f"{url} unexpected sharing image dimensions")
        for link in page.links:
            dest = urlsplit(urljoin(url, link))
            if dest.scheme or dest.netloc:
                continue
            target = unquote(dest.path)
            if target in pages:
                if dest.fragment and unquote(dest.fragment) not in pages[target].ids:
                    errors.append(f"{url} missing anchor {link}")
            elif not (root / target.lstrip("/")).is_file():
                errors.append(f"{url} missing file {link}")

        charts += page.canvases
        if sum(s.count("new Chart(") for s in page.scripts) != page.canvases:
            errors.append(f"{url} expected one initializer per chart")
        for script in page.scripts:
            result = subprocess.run(["node", "--check"], input=script, text=True, capture_output=True)
            if result.returncode:
                errors.append(f"{url} {result.stderr}")

    if not pages or not charts:
        errors.append("Expected documentation pages and chart demos")
    if errors:
        raise SystemExit("\n".join(sorted(set(errors))))
    print(f"Checked local links and anchors on {len(pages)} pages and {sum(len(p.scripts) for p in pages.values())} demo scripts ({charts} charts).")


if __name__ == "__main__":
    check(Path(sys.argv[1] if len(sys.argv) > 1 else "site"))
