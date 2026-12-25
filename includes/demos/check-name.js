async function checkName(input) {
    const name = input.trim();
    if (name.length < 3) {
        Swal.showValidationMessage("Enter at least three characters.");
        return false;
    }
    try {
        const response = await fetch(namesUrl);
        if (!response.ok) throw new Error();
        const names = Object.values(await response.json()).flat();
        if (names.some(item => item.toLowerCase() === name.toLowerCase())) {
            Swal.showValidationMessage("That name is already in use.");
            return false;
        }
        return name;
    } catch {
        Swal.showValidationMessage("Could not check availability. Try again.");
        return false;
    }
}
document.getElementById("check-name").onclick = async () => {
    const result = await Swal.fire(nameOptions);
    if (result.isConfirmed)
        document.getElementById("availability").textContent = result.value + " is available.";
};
