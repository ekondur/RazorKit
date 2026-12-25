"""Run WCAG A/AA checks against representative pages in both palettes."""
import os
from pathlib import Path
import sys

from browser import BASE, serve
from playwright.sync_api import sync_playwright

PAGES = ("", "playground/", "datatables/", "chartjs/datasets/line/", "sweetalert2/",
         "tomselect/", "recipes/stock/", "recipes/remote/", "api/chartjs/", "releases/")
AXE = Path(__file__).parent / "node_modules/axe-core/axe.min.js"


def check(root):
    failures = 0
    with sync_playwright() as pw:
        browser = pw.chromium.launch(executable_path=os.getenv("CHROMIUM_PATH"))
        page = browser.new_page(viewport={"width": 1360, "height": 900}, reduced_motion="reduce")
        page.route("**/*", lambda route: serve(route, root))
        for path in PAGES:
            page.goto(BASE + path)
            if path == "playground/":
                page.locator("#stock tbody tr").first.wait_for()
            page.add_script_tag(path=AXE)
            for scheme in ("default", "slate"):
                page.evaluate("scheme => document.body.dataset.mdColorScheme = scheme", scheme)
                page.wait_for_timeout(300)  # Let Material finish its color transition.
                issues = page.evaluate("""async () => {
                    const result = await axe.run({
                        runOnly: {type: "tag", values: ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa"]}
                    });
                    return result.violations.map(rule => [rule.id, rule.nodes.length,
                        rule.nodes.slice(0, 3).map(node => [node.target, node.failureSummary])]);
                }""")
                for rule, count, examples in issues:
                    failures += count
                    print(path or "/", scheme, rule, count, examples, flush=True)
        browser.close()
    if failures:
        raise SystemExit(f"axe found {failures} failing nodes across the tested pages and palettes")
    print(f"axe passed on {len(PAGES)} pages in light and dark themes.")


if __name__ == "__main__":
    check(Path(sys.argv[1] if len(sys.argv) > 1 else "site").resolve())
