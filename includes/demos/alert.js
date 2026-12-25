document.getElementById("draft").addEventListener("click", async () => {
    const result = await Swal.fire({
        title: "Save this draft?",
        text: "This example only changes the status on this page.",
        icon: "question", showDenyButton: true, showCancelButton: true,
        confirmButtonText: "Save", denyButtonText: "Discard",
        cancelButtonText: "Keep editing", focusCancel: true
    });
    document.getElementById("decision").textContent =
        result.isConfirmed ? "Draft saved" : result.isDenied ? "Draft discarded" : "Still editing";
});
