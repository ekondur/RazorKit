"""Build the public fluent API index directly from C# declarations."""
from collections import defaultdict
from html import escape
from pathlib import Path
import re

from mkdocs.exceptions import PluginError
from tree_sitter import Language, Parser
import tree_sitter_c_sharp

ROOT = Path(__file__).resolve().parents[2]
PARSER = Parser(Language(tree_sitter_c_sharp.language()))
PACKAGES = ("DataTables", "ChartJs", "SweetAlert2", "TomSelect")


def core_source(path):
    # Conditional declarations may share a single body. Keep line numbers intact.
    lines = path.read_text(encoding="utf-8-sig").splitlines()
    active = [True]
    for i, line in enumerate(lines):
        directive = line.strip()
        if directive == "#if NETCOREAPP":
            active.append(True)
        elif directive == "#else" and len(active) > 1:
            active[-1] = False
        elif directive == "#endif" and len(active) > 1:
            active.pop()
        elif directive.startswith(("#if", "#elif", "#else", "#endif")):
            raise PluginError(f"Unsupported API condition in {path}:{i+1}")
        elif all(active):
            continue
        lines[i] = ""
    if len(active) != 1:
        raise PluginError(f"Unclosed API condition in {path}")
    return "\n".join(lines).encode()


def public(node):
    return any(c.type == "modifier" and c.text == b"public" for c in node.children)


def declarations(node):
    for child in node.named_children:
        if child.type == "class_declaration" and public(child):
            yield child
        elif child.type in ("namespace_declaration", "declaration_list"):
            yield from declarations(child)


def invalid_declaration(node):
    # Implementation details (e.g. a local named 'async') need not parse.
    if not node.has_error or node.type in ("block", "arrow_expression_clause"):
        return False
    return node.is_error or node.is_missing or any(map(invalid_declaration, node.children))


def collect(package):
    folder = ROOT / "src" / package
    methods = defaultdict(list)
    bases = {}
    paths = [*(folder / "Builders").rglob("*.cs"), *folder.glob("*Extensions.cs")]
    for path in sorted(paths):
        data = core_source(path)
        root = PARSER.parse(data).root_node
        if invalid_declaration(root):
            raise PluginError(f"Cannot parse C# for the API reference in {path}")
        for cls in declarations(root):
            owner = cls.child_by_field_name("name").text.decode()
            for child in cls.named_children:
                if child.type == "base_list":
                    bases[owner] = child.named_children[0].text.decode().split("<")[0]
            for method in cls.child_by_field_name("body").named_children:
                if method.type != "method_declaration" or not public(method):
                    continue
                name = method.child_by_field_name("name").text.decode()
                start = method.child_by_field_name("returns").start_byte
                end = method.child_by_field_name("body").start_byte
                signature = re.sub(r"\s+", " ", data[start:end].decode()).strip()
                source = f"{path.relative_to(ROOT).as_posix()}#L{method.start_point.row + 1}"
                methods[owner].append((name, signature, source))
    if not methods.get("RKHelperExtensions") or len(methods) < 2:
        raise PluginError(f"Missing helper or builder declarations for {package}")
    return methods, bases


def reference(package, repo):
    methods, bases = collect(package)
    count = sum(map(len, methods.values()))
    lines = [
        f'<div class="rk-filter" hidden><label for="api-query">Filter {count} signatures</label>',
        '<input type="search" id="api-query" placeholder="Method, builder or parameter type">',
        '<output for="api-query" aria-live="polite"></output></div>', ""
    ]
    for owner in sorted(methods, key=lambda key: (key != "RKHelperExtensions", key)):
        lines.extend([f"## {owner} {{ #{owner.lower()} }}", ""])
        base = bases.get(owner)
        if base in methods:
            lines.extend([f"Also inherits [{base}](#{base.lower()}) methods.", ""])
        lines.append(f'<ul class="rk-api" data-owner="{owner}">')
        previous = None
        for name, signature, source in sorted(methods[owner]):
            anchor = f"{owner}-{name}".lower()
            ident = f' id="{anchor}"' if previous != name else ""
            previous = name
            lines.append(
                f'<li{ident}><a href="#{anchor}" aria-label="Link to {owner}.{name}">#</a>'
                f'<code>{escape(signature)}</code>'
                f'<a href="{repo}/blob/main/{source}" aria-label="Source for {escape(signature)}">Source</a></li>'
            )
        lines.extend(["</ul>", ""])
    lines.append('<script src="../../javascripts/reference.js"></script>')
    return "\n".join(lines)


def on_page_markdown(markdown, page, config, files):
    for package in PACKAGES:
        if page.file.src_uri == f"api/{package.lower()}.md":
            return markdown + "\n\n" + reference(package, config.repo_url)
    return markdown
