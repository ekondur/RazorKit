const namesUrl = "../products.json";
const nameOptions = {
    titleText: "Product name", input: "text", showCancelButton: true,
    showLoaderOnConfirm: true, preConfirm: checkName
};
--8<-- "demos/check-name.js"
