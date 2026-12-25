new Chart(document.getElementById("sales"), {
    type: "line",
    data: {
        labels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"],
        datasets: [
            {
                label: "Online", data: [24, 38, 32, 64, 52, 78],
                borderColor: "#7266ed", backgroundColor: "#7266ed24",
                fill: true, tension: 0.35
            },
            {
                label: "Retail", data: [12, 21, 17, 34, 29, 46],
                borderColor: "#079b86", borderDash: [6, 4], tension: 0.35
            }
        ]
    },
    options: {scales: {y: {beginAtZero: true}}}
});
