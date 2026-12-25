new Chart(document.getElementById("canvasId"), {
  "type": "radar",
  "data": {
    "labels": [
      "Eating",
      "Drinking",
      "Sleeping",
      "Designing",
      "Coding",
      "Cycling",
      "Running"
    ],
    "datasets": [
      {
        "data": [
          65.0,
          59.0,
          90.0,
          81.0,
          56.0,
          55.0,
          40.0
        ],
        "fill": true,
        "label": "My First Dataset",
        "type": "radar"
      },
      {
        "data": [
          28.0,
          48.0,
          40.0,
          19.0,
          96.0,
          27.0,
          100.0
        ],
        "fill": true,
        "label": "My Second Dataset",
        "type": "radar"
      }
    ]
  }
});
