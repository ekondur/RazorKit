document.addEventListener("DOMContentLoaded", () => {
    const table = $("#stock").DataTable();
    const form = document.getElementById("editor");
    const field = id => form.querySelector("#" + id);
    const record = field("record");
    const product = field("product");
    const group = field("group");
    const units = field("units");
    const feedback = field("feedback");

    function refreshRecords() {
        record.replaceChildren(new Option("New product", ""));
        table.rows().every(function () {
            record.add(new Option(table.cell(this.index(), 0).data(), this.index()));
        });
        record.onchange();
    }

    record.onchange = () => {
        const isNew = record.value === "";
        const read = column => table.cell(Number(record.value), column).data();
        product.value = isNew ? "" : read(0);
        group.value = isNew ? "Office" : read(1);
        units.value = isNew ? 1 : read(2);
        field("save").textContent = isNew ? "Add product" : "Save changes";
        field("delete").disabled = isNew;
        feedback.textContent = "";
    };

    form.onsubmit = event => {
        event.preventDefault();
        const name = product.value.trim();
        if (!name || Array.from(record.options).some(option =>
            option.value !== "" && option.value !== record.value &&
            option.text.toLowerCase() === name.toLowerCase())) {
            feedback.textContent = "Enter a unique product name.";
            return;
        }
        const cells = [name, group.value, units.valueAsNumber];
        // Plain JS uses arrays. The Razor helper binds named properties.
        const row = typeof table.column(0).dataSrc() === "number" ? cells :
            Object.fromEntries(cells.map((value, i) => [table.column(i).dataSrc(), value]));
        if (record.value === "") table.row.add(row);
        else table.row(Number(record.value)).data(row);
        table.draw(false);
        refreshRecords();
        feedback.textContent = name + " saved.";
    };

    field("delete").onclick = async () => {
        const index = Number(record.value);
        const name = table.cell(index, 0).data();
        const result = await Swal.fire({
            titleText: "Delete " + name + "?", icon: "warning",
            showCancelButton: true, focusCancel: true, confirmButtonText: "Delete"
        });
        if (!result.isConfirmed) return;
        table.row(index).remove().draw(false);
        refreshRecords();
        feedback.textContent = name + " deleted.";
    };
    refreshRecords();
});
