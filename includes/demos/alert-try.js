document.getElementById("success").onclick = () =>
    Swal.fire({title: "Export complete", text: "Your report is ready.", icon: "success"});

document.getElementById("notify").onclick = () =>
    Swal.fire({
        title: "Preferences saved", icon: "success", toast: true,
        position: "top-end", showConfirmButton: false, showCloseButton: true,
        timer: 3000, timerProgressBar: true
    });

document.getElementById("rename").onclick = async () => {
    const result = await Swal.fire({
        title: "Rename project", input: "text", inputLabel: "Project name",
        showCancelButton: true, confirmButtonText: "Rename",
        inputValidator: value => value.trim().length < 3 ? "Enter at least three characters" : undefined
    });
    if (result.isConfirmed)
        document.getElementById("project").textContent = "Project name: " + result.value.trim();
};
