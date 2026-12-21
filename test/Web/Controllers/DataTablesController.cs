using Microsoft.AspNetCore.Mvc;
using RazorKit.DataTables;
using RazorKit.Web.Test.Models;

namespace RazorKit.Web.Test.Controllers;

public class DataTablesController : Controller
{
    private static readonly Product[] Products =
    [
        new(1, "Atlas", "Office", 10.50m, 5),
        new(2, "Bursa", "Travel", 15.50m, 7),
        new(3, "Ceviz", null, 12.75m, 4),
        new(4, "Deniz", "Office", 20.50m, 7),
        new(5, "Ege", "Travel", 25.00m, 2),
        new(6, "Fener", "Office", 30.00m, 5),
        new(7, "İzmir", "Travel", 19.25m, 9),
        new(8, "Şile", "Travel", 41.00m, 1)
    ];

    public IActionResult Index() => View();
    public IActionResult ServerSide() => View();
    public IActionResult Filtering() => View();
    public IActionResult Localization() => View();
    public IActionResult LocalData() => View(Products);
    public IActionResult Commands() => View(Products);
    public IActionResult Export() => View(Products);
    public IActionResult Extensions() => View(Products);

    [HttpPost]
    public IActionResult Rows(DataRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (request.Start < 0 || request.Length < -1) return BadRequest("Invalid page bounds.");
        return Json(Products.AsQueryable().ToDataResult(request));
    }
}
