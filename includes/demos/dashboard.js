--8<-- "demos/table.js"
new TomSelect("#category", {
    options: ["Office", "Travel", "Home"].map(text => ({value: text, text})),
    maxItems: 1, placeholder: "All categories", plugins: ["clear_button"]
});
new Chart(document.getElementById("inventory"), {
    type: "bar",
    data: {
        labels: ["Office", "Travel", "Home"],
        datasets: [{label: "Units", data: [0, 0, 0], backgroundColor: "#7266ed"}]
    },
    options: {scales: {y: {beginAtZero: true}}}
});
const resetOptions = {
    title: "Clear both filters?", showCancelButton: true,
    confirmButtonText: "Clear", focusCancel: true
};
--8<-- "demos/connect.js"
