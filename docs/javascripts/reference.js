(() => {
    const filter = document.querySelector(".rk-filter");
    const input = filter.querySelector("input");
    const output = filter.querySelector("output");
    const groups = Array.from(document.querySelectorAll(".rk-api"), list => ({
        list,
        heading: document.getElementById(list.dataset.owner.toLowerCase()),
        rows: Array.from(list.children, row => ({
            row,
            text: (list.dataset.owner + " " + row.querySelector("code").textContent).toLowerCase()
        }))
    }));

    function update() {
        const words = input.value.trim().toLowerCase().split(/\s+/);
        let count = 0;
        for (const {list, heading, rows} of groups) {
            const before = count;
            for (const {row, text} of rows) {
                row.hidden = !words.every(word => text.includes(word));
                if (!row.hidden) count++;
            }
            list.hidden = heading.hidden = count === before;
            if (heading.nextElementSibling !== list) heading.nextElementSibling.hidden = list.hidden;
        }
        output.textContent = count ? count + (count === 1 ? " match" : " matches") : "No matches. Try fewer words.";
    }

    function clear() {
        input.value = "";
        update();
    }

    input.addEventListener("input", update);
    input.addEventListener("keydown", event => {
        if (event.key === "Escape") clear();
    });
    // Material's table of contents can point to a group hidden by the filter.
    window.addEventListener("hashchange", () => {
        const target = document.getElementById(location.hash.slice(1));
        if (target?.closest("[hidden]")) {
            clear();
            target.scrollIntoView();
        }
    });
    filter.hidden = false;
    update();
})();
