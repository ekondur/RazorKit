"""Assemble a single Pages artifact from current docs and tagged mike builds."""
from html import escape
import json
import os
from pathlib import Path
import subprocess
import sys
import tarfile
from tempfile import TemporaryDirectory

from releases import ROOT, git, releases, summary


def extract(repo, ref, target, *paths):
    # Stream only documentation inputs, never the project's .git or build output.
    with subprocess.Popen(["git", "archive", ref, *paths], cwd=repo, stdout=subprocess.PIPE) as proc:
        with tarfile.open(fileobj=proc.stdout, mode="r|") as archive:
            archive.extractall(target, filter="data")
        if proc.wait():
            raise RuntimeError(f"Could not extract {ref}")


def snapshots(site, versions, repo):
    def run(*args, cwd=repo):
        subprocess.run(args, cwd=cwd, check=True)

    run("git", "init", "-q")
    run("git", "config", "user.name", "Documentation build")
    run("git", "config", "user.email", "docs@example.invalid")
    run("git", "commit", "-q", "--allow-empty", "-m", "Build versioned documentation")
    for version in versions:
        project = repo / version
        project.mkdir()
        ref = f"refs/tags/v{version}"
        paths = git("ls-tree", "--name-only", ref, "--", "docs", "mkdocs.yml", "Directory.Build.props",
                    "tools/docs", "src", "includes", "test/Web/wwwroot", "release-notes").splitlines()
        if not {"docs", "mkdocs.yml"}.issubset(paths):
            raise RuntimeError(f"Missing MkDocs sources at {ref}")
        extract(ROOT, ref, project, *paths)
        if (project / "tools/docs/releases.py").exists():
            folder = project / "release-notes"
            folder.mkdir(exist_ok=True)
            for before, release in zip(["2.1.1", *versions], versions):
                path = folder / f"{release}.md"
                if not path.exists():
                    path.write_text(summary(release, before), encoding="utf-8")
                if release == version:
                    break
        run("mike", "deploy", "--ignore-remote-status", "--branch", "archive", version, cwd=project)
    extract(repo, "archive", site)


def link(base, page, destination):
    # Some pages (e.g. Playground) did not exist at earlier tags.
    target = destination / page
    if not target.is_file():
        target = destination / "index.html"
    return escape(Path(os.path.relpath(target.parent, base)).as_posix() + "/")


def add_selector(site, versions):
    roots = {"Current": site, **{v: site / v for v in versions}}
    for path in site.rglob("index.html"):
        relative = path.relative_to(site)
        active = relative.parts[0] if relative.parts[0] in versions else "Current"
        page = path.relative_to(roots[active])
        html = path.read_text(encoding="utf-8")
        marker = '<div class="md-header__title"'
        if html.count(marker) != 1:
            raise RuntimeError(f"Missing Material header in {path}")
        options = []
        for name, directory in roots.items():
            target = link(path.parent, page, directory)
            selected = " selected" if name == active else ""
            options.append(f'<option value="{target}"{selected}>{name}</option>')
        selector = '<select id="rk-version" aria-label="Documentation version">' + "".join(options) + "</select>"
        base = Path(os.path.relpath(site, path.parent)).as_posix()
        assets = (f'<link rel="stylesheet" href="{base}/stylesheets/versions.css">'
                  f'<script defer src="{base}/javascripts/versions.js"></script>')
        html = html.replace("</head>", assets + "</head>", 1).replace(marker, selector + marker, 1)
        if active != "Current":
            html = html.replace("</head>", '<meta name="robots" content="noindex,follow"></head>', 1)
            banner = (f'<aside class="rk-archive">Archived documentation for {active}. '
                      f'<a href="{link(path.parent, page, site)}">Open current documentation</a></aside>')
            html = html.replace('<article class="md-content__inner md-typeset">',
                                '<article class="md-content__inner md-typeset">' + banner, 1)
            if banner not in html:
                raise RuntimeError(f"Missing archive notice in {path}")
        path.write_text(html, encoding="utf-8")


def build(site):
    versions = releases()
    if not versions or not (site / "index.html").is_file():
        raise SystemExit("Build MkDocs first and fetch the full release tag history.")
    if (site / "versions.json").exists():
        raise SystemExit("Rebuild the current site with a clean MkDocs build before packaging.")
    with TemporaryDirectory() as tmp:
        snapshots(site, versions, Path(tmp))
    manifest = json.loads((site / "versions.json").read_text(encoding="utf-8"))
    ordered = [record["version"] for record in manifest]
    if set(ordered) != set(versions):
        raise RuntimeError("Incomplete mike manifest")
    add_selector(site, ordered)
    print("Packaged current documentation and", ", ".join(ordered))


if __name__ == "__main__":
    build(Path(sys.argv[1] if len(sys.argv) > 1 else "site").resolve())
