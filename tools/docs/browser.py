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


def playground(page):
    page.goto(BASE + "playground/")
    code = page.locator("#razor-source")
    expect(page.locator("#stock tbody tr")).to_have_count(3)
    assert page.evaluate("!window.Chart && !window.Swal && !window.TomSelect")
    page.select_option('[name="pageLength"]', "5")
    expect(page.locator("#stock tbody tr")).to_have_count(5)
    expect(code).to_contain_text(".PageLength(5)")
    page.uncheck('[name="searching"]')
    expect(page.locator(".dt-search")).to_have_count(0)
    page.click("#settings [type=reset]")
    expect(page.locator("#stock tbody tr")).to_have_count(3)
    expect(page.locator(".dt-search")).to_be_visible()
    page.click('[data-package="chartjs"]')
    page.select_option('[name="kind"]', "Bar")
    expect(code).to_contain_text("ds.Bar()")
    assert page.evaluate('Chart.getChart("sales").config.type') == "bar"
    expect(page.locator("#preview canvas")).to_have_count(1)
    page.click('[data-package="sweetalert2"]')
    page.select_option('[name="icon"]', "success")
    page.click("#open-alert")
    expect(page.locator(".swal2-title")).to_have_text("Changes saved")
    page.click(".swal2-confirm")
    page.click('[data-package="tomselect"]')
    page.check('[name="create"]')
    expect(code).to_contain_text(".Create(true)")
    page.fill("#preview .ts-control input", "Feature")
    expect(page.locator("#preview .ts-dropdown .create")).to_contain_text("Feature")
    page.keyboard.press("Enter")
    expect(page.locator("#preview .ts-control .item")).to_contain_text("Feature")
    page.keyboard.press("Escape")
    page.click("#copy-razor")
    expect(page.locator("#copy-status")).to_contain_text("Cop")
    assert page.evaluate("document.body.scrollWidth <= innerWidth")


def stock_editor(page):
    total = page.locator("#totalStock")
    expect(total).to_have_text("6 matching / 75 units")
    page.fill("#product", "Maple")
    page.fill("#units", "5")
    page.click("#save")
    expect(total).to_have_text("7 matching / 80 units")
    page.select_option("#record", label="Maple")
    page.select_option("#group", "Travel")
    page.click("#save")
    assert page.evaluate('Chart.getChart("inventory").data.datasets[0].data') == [23, 24, 33]
    page.select_option("#record", label="Maple")
    page.click("#delete")
    page.click(".swal2-cancel")
    expect(total).to_have_text("7 matching / 80 units")
    page.click("#delete")
    page.click(".swal2-confirm")
    expect(total).to_have_text("6 matching / 75 units")


def dependent(page):
    expect(page.locator("#load-status")).to_have_text("2 products in Office")
    page.select_option("#department", "Travel")
    expect(page.locator("#load-status")).to_have_text("2 products in Travel")
    assert page.evaluate('Object.keys(document.getElementById("item").tomselect.options)') == ["Breeze", "Delta"]


def availability(page):
    page.click("#check-name")
    page.fill(".swal2-input", "Atlas")
    page.click(".swal2-confirm")
    expect(page.locator(".swal2-validation-message")).to_contain_text("already in use")
    page.fill(".swal2-input", "Maple")
    page.click(".swal2-confirm")
    expect(page.locator("#availability")).to_have_text("Maple is available.")


def versions(page):
    page.goto(BASE + "datatables/")
    selector = page.get_by_role("combobox", name="Documentation version")
    expect(selector).to_be_visible()
    for version in ("2.1.2", "2.2.0", "2.2.1"):
        selector.select_option(label=version)
        page.wait_for_url(BASE + version + "/datatables/")
        expect(page.locator(".rk-archive")).to_contain_text(version)
        assert page.evaluate("document.body.scrollWidth <= innerWidth")
    page.locator(".rk-archive a").click()
    page.wait_for_url(BASE + "datatables/")
    page.goto(BASE + "playground/")
    selector.select_option(label="2.1.2")
    page.wait_for_url(BASE + "2.1.2/")
    selector.select_option(label="Current")
    page.wait_for_url(BASE)
    page.goto(BASE + "releases/")
    expect(page.locator("#v2-2-1")).to_be_visible()


def check(root):
    errors = []
    with sync_playwright() as playwright:
        browser = playwright.chromium.launch(executable_path=os.getenv("CHROMIUM_PATH"))
        page = browser.new_page(viewport={"width": 1280, "height": 900})
        page.set_default_timeout(6000)
        page.route("**/*", lambda route: serve(route, root))
        page.on("pageerror", lambda error: errors.append(str(error)))
        page.goto(BASE)
        for width in (360, 390, 768, 1280):
            page.set_viewport_size({"width": width, "height": 900})
            hero = page.locator(".rk-hero").bounding_box()
            home = page.locator(".rk-home").bounding_box()
            assert abs(hero["width"] - home["width"]) < 1, (width, hero, home)
            for button in page.locator(".md-content__button:visible").all():
                box = button.bounding_box()
                assert box["y"] + box["height"] <= hero["y"], (width, box, hero)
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

        search = page.locator('[data-md-component="search-query"]')
        search.click()
        search.press_sequentially("ColumnFilters", delay=40)
        page.locator('.md-search-result__link[href*="datatables/filters/"]').first.wait_for()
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
        playground(page)
        page.goto(BASE + "recipes/stock/")
        stock_editor(page)
        page.goto(BASE + "recipes/remote/")
        dependent(page)
        availability(page)
        if (root / "versions.json").exists():
            versions(page)
            print("Chromium passed version navigation and missing-page fallback checks.")
        browser.close()
    if errors:
        raise RuntimeError("\n".join(errors))
    print("Chromium passed home, mobile tabs, inventory dashboard, API reference, playground and recipe checks.")


if __name__ == "__main__":
    check(Path(sys.argv[1] if len(sys.argv) > 1 else "site").resolve())
