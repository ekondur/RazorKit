new DataTable("#stock", {
    data: [
        ["Atlas", "Office", 18],
        ["Breeze", "Travel", 7],
        ["Cedar", "Home", 24],
        ["Delta", "Travel", 12],
        ["Ember", "Home", 9],
        ["Flint", "Office", 5]
    ],
    columns: [{title: "Product"}, {title: "Category"}, {title: "Stock"}],
    pageLength: 3,
    layout: {topStart: null, bottomStart: null}
});
