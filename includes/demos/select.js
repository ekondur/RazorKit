new TomSelect("#languages", {
    options: ["C#", "JavaScript", "Python", "Rust", "Go", "Swift"]
        .map(text => ({value: text, text})),
    items: ["C#", "JavaScript"],
    maxItems: 4,
    placeholder: "Find a language",
    plugins: ["remove_button", "clear_button"]
});
