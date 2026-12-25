"""Use the same release notes for MkDocs and the NuGet workflow artifact."""
from pathlib import Path
import re
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]
REPO = "https://github.com/ekondur/RazorKit"
STABLE = re.compile(r"v(\d+)\.(\d+)\.(\d+)")


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT, encoding="utf-8").strip()


def releases():
    # A mike snapshot has no project history. Its notes are supplied by the packager.
    if (ROOT / ".git").exists():
        tags = git("tag", "--merged", "HEAD", "--list", "v*").splitlines()
    else:
        tags = ["v" + path.stem for path in (ROOT / "release-notes").glob("*.md")]
    versions = []
    for tag in tags:
        match = STABLE.fullmatch(tag)
        if match:
            number = tuple(map(int, match.groups()))
            if number >= (2, 1, 2):
                versions.append((number, tag[1:]))
    return [version for _, version in sorted(versions)]


def summary(version, previous):
    path = ROOT / "release-notes" / f"{version}.md"
    if path.exists():
        body = path.read_text(encoding="utf-8").strip()
    else:
        # Escape commit subjects so they cannot introduce HTML or Markdown directives.
        entries = git("log", "--no-merges", "--format=%H %s",
                      f"v{previous}..v{version}")
        changes = []
        for line in entries.splitlines():
            sha, _, subject = line.partition(" ")
            title = "".join(c if c.isalnum() or c in " .,:-()" else f"&#{ord(c)};" for c in subject)
            changes.append(f"- {title} ([{sha[:8]}]({REPO}/commit/{sha}))")
        body = "### Changes\n\n" + "\n".join(changes)
    return body


def notes(version, previous):
    return f"{summary(version, previous)}\n\n[Full comparison]({REPO}/compare/v{previous}...v{version})"


def on_page_markdown(markdown, page, config, files):
    if page.file.src_uri != "releases/index.md":
        return markdown
    versions = releases()
    # Keep curated notes available in shallow clones and source downloads.
    if (ROOT / ".git").exists() and git("rev-parse", "--is-shallow-repository") == "true":
        versions = sorted(set(versions) | {p.stem for p in (ROOT / "release-notes").glob("*.md")},
                          key=lambda v: tuple(map(int, v.split("."))))
    blocks = []
    for previous, version in zip(["2.1.1", *versions], versions):
        anchor = version.replace(".", "-")
        blocks.append(f"## {version} {{ #v{anchor} }}\n\n"
                      f"[GitHub release]({REPO}/releases/tag/v{version})\n\n"
                      + notes(version, previous))
    return markdown.replace("<!-- release-notes -->", "\n\n".join(reversed(blocks)))


if __name__ == "__main__":
    tag = sys.argv[1]
    if not STABLE.fullmatch(tag):
        raise SystemExit("Expected a stable vX.Y.Z tag")
    history = ["2.1.1", *releases()]
    version = tag[1:]
    previous = history[history.index(version) - 1]
    Path(sys.argv[2]).write_text(f"# RazorKit {version}\n\n{notes(version, previous)}\n", encoding="utf-8")
