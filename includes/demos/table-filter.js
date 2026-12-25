const team = new DataTable("#team", {
    columns: [{title: "Name"}, {title: "Department"}],
    data: [["Ada", "Support"], ["Deniz", "Engineering"],
           ["Elif", "Support"], ["Noah", "Engineering"]],
    paging: false
});
document.getElementById("department").onchange = event => {
    team.column(1).search(event.target.value, {exact: true}).draw();
};
