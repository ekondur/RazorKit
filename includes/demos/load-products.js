document.addEventListener("DOMContentLoaded", () => {
    const parent = document.getElementById("department");
    const child = document.getElementById("item").tomselect;
    const status = document.getElementById("load-status");
    let pending;
    async function load() {
        pending?.abort();
        const request = new AbortController();
        pending = request;
        child.clear();
        child.clearOptions();
        child.disable();
        status.textContent = "Loading products…";
        try {
            const response = await fetch(productsUrl, {signal: request.signal});
            if (!response.ok) throw new Error();
            const groups = await response.json();
            if (request !== pending) return;
            const items = groups[parent.value];
            child.addOptions(items.map(text => ({value: text, text})));
            child.refreshOptions(false);
            child.enable();
            status.textContent = items.length + " products in " + parent.value;
        } catch {
            if (request === pending)
                status.textContent = "Loading failed. Change departments to retry.";
        }
    }
    parent.onchange = load;
    load();
});
