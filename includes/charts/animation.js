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
        "data": [
          65.0,
          59.0,
          80.0,
          81.0,
          26.0,
          55.0,
          40.0
        ],
        "label": "Looping tension",
        "type": "line",
        "borderColor": "rgb(75, 192, 192)"
      }
    ]
  },
  "options": {
    "scales": {
      "y": {
        "min": 0,
        "max": 100
      }
    },
    "animations": {
      "tension": {
        "duration": 1000,
        "easing": "linear",
        "loop": true,
        "from": 1,
        "to": 0
      }
    }
  }
});
