new Chart(document.getElementById("canvasId"), {
  "data": {
    "labels": [
      "January",
      "February",
      "March",
      "April"
    ],
    "datasets": [
      {
        "data": [
          10.0,
          20.0,
          30.0,
          40.0
        ],
        "label": "Bar Dataset",
        "type": "bar"
      },
      {
        "data": [
          50.0,
          40.0,
          45.0,
          50.0
        ],
        "label": "Line Dataset",
        "type": "line"
      }
    ]
  }
});
