new Chart(document.getElementById("canvasId1"), {
  "type": "doughnut",
  "data": {
    "labels": [
      "Red",
      "Blue",
      "Yellow"
    ],
    "datasets": [
      {
        "hoverOffset": 4,
        "data": [
          300,
          50,
          100
        ],
        "label": "Doughnut Dataset",
        "type": "doughnut",
        "backgroundColor": [
          "#0e9afd",
          "#ff6285",
          "#ff9f46"
        ]
      }
    ]
  }
});
