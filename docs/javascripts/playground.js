// Each example uses the same settings and sample data for the browser and Razor.
(() => {
    const settings = document.querySelector("#settings");
    const options = document.querySelector("#options");
    const preview = document.querySelector("#preview");
    const source = document.querySelector("#razor-source");
    const copy = document.querySelector("#copy-razor");
    const status = document.querySelector("#copy-status");
    const buttons = document.querySelectorAll(".rk-switch button");
    const assets = JSON.parse(document.currentScript.dataset.assets);
    const loaded = new Map();

    function load(url) {
        if (!loaded.has(url)) {
            const promise = new Promise((resolve, reject) => {
                const css = url.endsWith(".css");
                const tag = document.createElement(css ? "link" : "script");
                tag.onload = resolve;
                tag.onerror = () => {
                    loaded.delete(url);
                    tag.remove();
                    reject(new Error(url));
                };
                if (css) {
                    tag.rel = "stylesheet";
                    tag.href = url;
                } else {
                    // Preserve dependency order while fetching scripts in parallel.
                    tag.async = false;
                    tag.src = url;
                }
                document.head.append(tag);
            });
            loaded.set(url, promise);
        }
        return loaded.get(url);
    }

    const packages = {
        datatables: {
            fields: {pageLength: ["Rows per page", [3, 5, 10]], searching: ["Search", true],
                ordering: ["Column ordering", true], paging: ["Pagination", true]},
            render: table
        },
        chartjs: {
            fields: {kind: ["Chart type", ["Line", "Bar"]], color: ["Series color", ["Indigo", "Teal", "Orange"]],
                series: ["Dataset", ["Orders", "Returns"]], zero: ["Start at zero", true]},
            render: chart
        },
        sweetalert2: {
            fields: {icon: ["Icon", ["question", "success", "info", "warning", "error"]],
                showCancelButton: ["Cancel button", true], showCloseButton: ["Close button", false],
                reverseButtons: ["Reverse buttons", false]},
            render: alert
        },
        tomselect: {
            fields: {maxItems: ["Selection limit", [2, 3, 4]], create: ["Allow new tags", false],
                closeAfterSelect: ["Close after selection", false], remove: ["Remove buttons", true]},
            render: select
        }
    };
    let current;
    let instance;

    function table({pageLength, searching, ordering, paging}) {
        const rows = [["Atlas", 18], ["Breeze", 7], ["Cedar", 24], ["Delta", 12], ["Ember", 9], ["Flint", 5]];
        preview.innerHTML = '<div class="rk-table"><table id="stock" class="display" aria-label="Product stock"></table></div>';
        instance = new DataTable("#stock", {
            data: rows, columns: [{title: "Product"}, {title: "Stock"}],
            layout: {topStart: null, bottomStart: null}, pageLength, searching, ordering, paging
        });
        return `@functions {
    public class StockItem
    {
        public string Product { get; set; } = "";
        public int Stock { get; set; }
    }
}
@(Html.DataTable<StockItem>().Name("stock")
    .Columns(c => c.Field(x => x.Product).Field(x => x.Stock))
    .DataSource(new object[] {
${rows.map(([product, stock]) => `        new StockItem { Product = "${product}", Stock = ${stock} }`).join(",\n")}
    })
    .Layout(l => l.Set("topStart", null).Set("bottomStart", null))
    .PageLength(${pageLength}).Paging(${paging})
    .Searching(${searching}).Ordering(${ordering})
    .Render())`;
    }

    function chart({kind, color, series, zero}) {
        const labels = ["Jan", "Feb", "Mar", "Apr", "May", "Jun"];
        const values = series === "Orders" ? [24, 38, 32, 64, 52, 78] : [6, 9, 3, 8, 4, 7];
        const hex = {Indigo: "#7266ed", Teal: "#079b86", Orange: "#db6c26"}[color];
        preview.innerHTML = '<canvas id="sales"></canvas>';
        instance = new Chart(document.getElementById("sales"), {
            type: kind.toLowerCase(),
            data: {labels, datasets: [{label: series, data: values, backgroundColor: hex, borderColor: hex}]},
            options: {scales: {y: {beginAtZero: zero}}}
        });
        return `@(Html.Chart("sales")
    .Data(d => d.Labels("${labels.join('", "')}")
        .Datasets(ds => ds.${kind}().Label("${series}")
            .Data(${values.join(", ")})
            .BackgroundColor("${hex}").BorderColor("${hex}")))
    .Options(o => o.Scales(s => s.ScaleId("y").BeginAtZero(${zero})))
    .Render())`;
    }

    function alert(config) {
        const title = {question: "Save changes?", success: "Changes saved", info: "Draft available",
            warning: "Unsaved changes", error: "Save failed"}[config.icon];
        preview.innerHTML = '<div class="rk-demo rk-alert"><button type="button" id="open-alert">Open dialog</button><output></output></div>';
        preview.querySelector("output").textContent = title;
        preview.querySelector("button").onclick = () => Swal.fire({titleText: title, ...config});
        return `@{
    var dialog = Html.Swal().TitleText("${title}").Icon("${config.icon}")
        .ShowCancelButton(${config.showCancelButton})
        .ShowCloseButton(${config.showCloseButton})
        .ReverseButtons(${config.reverseButtons});
}
<button type="button" id="open-alert">Open dialog</button>
<script>
    document.getElementById("open-alert").onclick = () => {
        @dialog.Fire()
    };
</script>`;
    }

    function select({maxItems, create, closeAfterSelect, remove}) {
        const tags = ["Bug", "Design", "Testing", "Documentation"];
        preview.innerHTML = '<div class="rk-select"><label for="tags">Issue labels</label><select id="tags" aria-label="Issue labels" multiple></select></div>';
        instance = new TomSelect("#tags", {
            options: tags.map(text => ({value: text, text})), placeholder: "Choose labels",
            maxItems, create, closeAfterSelect, plugins: remove ? ["remove_button"] : []
        });
        return `<label for="tags">Issue labels</label>
@(Html.TomSelect("tags").Multiple()
    .Options(o => o${tags.map(tag => `.Add("${tag}", "${tag}")`).join("\n        ")})
    .Placeholder("Choose labels")
    .MaxItems(${maxItems}).Create(${create})
    .CloseAfterSelect(${closeAfterSelect})${remove ? "\n    .Plugins(p => p.RemoveButton())" : ""}
    .Render())`;
    }

    function render() {
        instance?.destroy();
        instance = null;
        preview.replaceChildren();
        status.textContent = "";
        const values = {};
        for (const [key, [, choices]] of Object.entries(current.fields)) {
            const input = settings.elements.namedItem(key);
            values[key] = Array.isArray(choices) ? choices[input.selectedIndex] : input.checked;
        }
        source.textContent = "@using RazorKit\n\n" + current.render(values);
    }

    let generation = 0;
    async function choose(key, reset = false) {
        if (!reset && current === packages[key] && options.childElementCount) return;
        current = packages[key];
        instance?.destroy();
        instance = null;
        preview.replaceChildren();
        options.replaceChildren();
        for (const button of buttons) {
            const active = button.dataset.package === key;
            button.setAttribute("aria-pressed", String(active));
            if (active) document.querySelector("#preview-name").textContent = button.textContent;
        }
        const requested = ++generation;
        copy.disabled = true;
        source.textContent = "";
        status.textContent = "Loading…";
        try {
            await Promise.all(assets[key].map(load));
        } catch {
            if (requested === generation) status.textContent = "Loading failed. Choose the package again to retry.";
            return;
        }
        if (requested !== generation) return;
        for (const [name, [caption, choices]] of Object.entries(current.fields)) {
            const label = document.createElement("label");
            label.textContent = caption;
            const input = document.createElement(Array.isArray(choices) ? "select" : "input");
            input.name = name;
            if (Array.isArray(choices)) {
                for (const choice of choices) input.add(new Option(choice, choice));
            } else {
                input.type = "checkbox";
                input.defaultChecked = choices;
            }
            label.append(input);
            options.append(label);
        }
        render();
        copy.disabled = false;
    }

    for (const button of buttons) button.onclick = () => {
        const url = new URL(location.href);
        url.searchParams.set("package", button.dataset.package);
        history.replaceState(null, "", url);
        choose(button.dataset.package);
    };
    settings.onchange = render;
    settings.onreset = event => {
        event.preventDefault();
        choose(document.querySelector(".rk-switch [aria-pressed=true]").dataset.package, true);
    };
    copy.onclick = async () => {
        try {
            await navigator.clipboard.writeText(source.textContent);
            status.textContent = "Copied";
        } catch {
            const range = document.createRange();
            range.selectNodeContents(source);
            const selection = getSelection();
            selection.removeAllRanges();
            selection.addRange(range);
            status.textContent = "Code selected. Use your device’s Copy command.";
        }
    };
    const key = new URL(location.href).searchParams.get("package");
    choose(Object.hasOwn(packages, key) ? key : "datatables");
})();
