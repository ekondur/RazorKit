new Chart(document.getElementById("canvasId"), {
  "type": "scatter",
  "data": {
    "datasets": [
      {
        "data": [
          {
            "x": -10,
            "y": 0
          },
          {
            "x": 0,
            "y": 10
          },
          {
            "x": 10,
            "y": 5
          },
          {
            "x": 0.5,
            "y": 5.5
          }
        ],
        "label": "Scatter Dataset",
        "type": "scatter",
        "backgroundColor": "rgb(255, 99, 132)"
      }
    ]
  },
  "options": {
    "scales": {
      "x": {
        "type": "linear",
        "position": "bottom"
      }
    }
  }
});
