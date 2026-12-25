new Chart(document.getElementById("canvasId2"), {
  "type": "pie",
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
        "label": "Pie Dataset",
        "type": "pie",
        "backgroundColor": [
          "#0e9afd",
          "#ff6285",
          "#ff9f46"
        ]
      }
    ]
  }
});
