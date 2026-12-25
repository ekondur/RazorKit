document.addEventListener("DOMContentLoaded", () => {
    const table = $("#stock").DataTable();
    const category = document.getElementById("category").tomselect;
    const chart = Chart.getChart("inventory");
    const output = document.getElementById("totalStock");

    function refresh() {
        const totals = new Map(chart.data.labels.map(label => [label, 0]));
        const rows = table.rows({search: "applied"});
        rows.every(function () {
            const group = table.cell(this.index(), 1).data();
            const units = Number(table.cell(this.index(), 2).data());
            totals.set(group, totals.get(group) + units);
        });
        const values = Array.from(totals.values());
        chart.data.datasets[0].data = values;
        chart.update("none");
        const total = values.reduce((sum, n) => sum + n, 0);
        output.textContent = rows.count() + " matching / " + total + " units";
        chart.canvas.setAttribute("aria-label", Array.from(totals,
            ([label, n]) => label + ": " + n + " units").join(", "));
    }

    table.on("draw", refresh);
    refresh();
    category.on("change", () => {
        table.column(1).search(category.items[0] || "", {exact: true}).draw();
    });
    document.getElementById("resetStock").onclick = async () => {
        const result = await Swal.fire(resetOptions);
        if (!result.isConfirmed) return;
        category.clear(true);
        table.search("").column(1).search("").draw();
    };
});
