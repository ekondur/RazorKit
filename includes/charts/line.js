new Chart(document.getElementById("canvasId"), {
  "type": "line",
  "data": {
    "labels": [
      "January",
      "February",
      "March",
      "April",
      "May",
      "June",
      "July"
    ],
    "datasets": [
      {
        "fill": false,
        "tension": 0.1,
        "data": [
          65.0,
          59.0,
          80.0,
          81.0,
          56.0,
          55.0,
          40.0
        ],
        "label": "Line Chart",
        "type": "line",
        "borderColor": "rgb(75, 192, 192)"
      }
    ]
  }
});
