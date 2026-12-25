new TomSelect("#tags", {
    options: ["Bug", "Design", "Testing", "Documentation"].map(text => ({value: text, text})),
    create: true, createFilter: /^[A-Za-z]+$/, persist: false,
    placeholder: "Select or type a label", hideSelected: false,
    closeAfterSelect: false, plugins: ["checkbox_options", "remove_button"]
});
