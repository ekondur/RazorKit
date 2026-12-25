new Chart(document.getElementById("canvasId"), {
  "type": "bubble",
  "data": {
    "datasets": [
      {
        "data": [
          {
            "x": 20,
            "y": 30,
            "r": 15
          },
          {
            "x": 40,
            "y": 10,
            "r": 10
          }
        ],
        "label": "Bubble Dataset",
        "type": "bubble"
      }
    ]
  }
});
