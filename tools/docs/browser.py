"""Exercise the generated site in Chromium without external network access."""
import os
from pathlib import Path
import sys
from urllib.parse import unquote, urlsplit

from playwright.sync_api import expect, sync_playwright

BASE = "https://docs.test/RazorKit/"


def serve(route, root):
    url = route.request.url
    if not url.startswith(BASE):
        return route.abort()
    path = (root / unquote(urlsplit(url[len(BASE):]).path)).resolve()
    if path.is_dir():
        path = path / "index.html"
    if path.is_relative_to(root) and path.is_file():
        return route.fulfill(path=path)
    route.fulfill(status=404)


def dashboard(page):
    output = page.locator("#totalStock")
    expect(output).to_have_text("6 matching / 75 units")
    page.locator(".dt-paging .next").click()
    expect(page.locator("#stock tbody")).to_contain_text("Delta")
    expect(output).to_have_text("6 matching / 75 units")
    page.locator(".ts-control input").fill("Travel")
    page.locator('.option[data-value="Travel"]').click()
    expect(output).to_have_text("2 matching / 19 units")
    search = page.locator(".dt-search input")
    search.fill("absent")
    expect(output).to_have_text("0 matching / 0 units")
    search.fill("Delta")
    expect(output).to_have_text("1 matching / 12 units")
    assert page.evaluate('Chart.getChart("inventory").data.datasets[0].data') == [0, 12, 0]
    page.locator("#resetStock").click()
    page.locator(".swal2-cancel").click()
    expect(output).to_have_text("1 matching / 12 units")
    page.locator("#resetStock").click()
    page.locator(".swal2-confirm").click()
    expect(output).to_have_text("6 matching / 75 units")
    expect(search).to_have_value("")
    assert page.evaluate('Chart.getChart("inventory").data.datasets[0].data') == [23, 19, 33]


def reference(page):
    for package, query, anchor in [
        ("datatables", "DataSource action", "datatablebuilder-datasource"),
        ("chartjs", "linedatasetbuilder double[]", "linedatasetbuilder-data"),
        ("sweetalert2", "ConfirmButtonText", "swalbuilder-confirmbuttontext"),
        ("tomselect", "TomSelectFor", "rkhelperextensions-tomselectfor"),
    ]:
        page.goto(BASE + "api/" + package + "/")
        assert page.evaluate("document.body.scrollWidth <= innerWidth"), package
        field = page.locator("#api-query")
        field.fill("no-method-with-this-name")
        expect(page.locator(".rk-api li:visible")).to_have_count(0)
        expect(page.locator(".rk-filter output")).to_contain_text("No matches")
        field.fill(query)
        rows = page.locator(".rk-api li:visible")
        expect(rows.first).to_be_visible()
        expect(rows.first.locator("a").first).to_have_attribute("href", "#" + anchor)
        field.press("Escape")
        expect(field).to_have_value("")
        expect(page.locator("#" + anchor)).to_be_visible()


def check(root):
    errors = []
    with sync_playwright() as playwright:
        browser = playwright.chromium.launch(executable_path=os.getenv("CHROMIUM_PATH"))
        page = browser.new_page(viewport={"width": 1280, "height": 900})
        page.set_default_timeout(6000)
        page.route("**/*", lambda route: serve(route, root))
        page.on("pageerror", lambda error: errors.append(str(error)))
        page.goto(BASE)
        expect(page.locator(".rk-card")).to_have_count(4)
        expect(page.locator("#stock tbody tr")).to_have_count(3)
        expect(page.locator(".ts-control")).to_be_visible()
        page.locator("#draft").click()
        page.locator(".swal2-confirm").click()
        expect(page.locator("#decision")).to_have_text("Draft saved")
        series = page.locator(".rk-series button").first
        series.press("Enter")
        expect(series).to_have_attribute("aria-pressed", "false")
        ticks = 'Chart.getChart("sales").scales.x.options.ticks.color'
        light = page.evaluate(ticks)
        page.locator('.md-header [data-md-component="palette"] label:visible').first.click()
        expect(page.locator("body")).to_have_attribute("data-md-color-scheme", "slate")
        page.wait_for_function(f"previous => {ticks} !== previous", arg=light)

        page.set_viewport_size({"width": 360, "height": 800})
        for path in ("datatables", "chartjs", "tomselect", "sweetalert2", "guides/dashboard"):
            page.goto(BASE + path + "/")
            assert page.evaluate("document.body.scrollWidth <= innerWidth"), path
            tabs = page.locator(".tabbed-set").first
            for label in ("Razor", "HTML", "JavaScript", "Preview"):
                tabs.locator(".tabbed-labels").get_by_text(label, exact=True).click()
                if label == "Razor":
                    expect(tabs.locator(".tabbed-block:visible")).to_contain_text("@using RazorKit")
                elif label == "Preview":
                    expect(tabs.locator(".rk-demo").first).to_be_visible()
        dashboard(page)
        page.goto(BASE + "guides/troubleshooting/")
        page.locator("details summary").first.click()
        expect(page.locator("details[open]")).to_have_count(1)
        reference(page)
        browser.close()
    if errors:
        raise RuntimeError("\n".join(errors))
    print("Chromium passed home, mobile tabs, inventory dashboard and API reference checks.")


if __name__ == "__main__":
    check(Path(sys.argv[1] if len(sys.argv) > 1 else "site").resolve())
