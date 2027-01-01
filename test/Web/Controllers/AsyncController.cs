using Microsoft.AspNetCore.Mvc;

namespace RazorKit.Web.Test.Controllers;

public class AsyncController : Controller
{
    public IActionResult Index() => View();

    public IActionResult People(string region) => Json(new
    {
        data = new[] { new { name = region == "west" ? "Ada" : "Ben" } }
    });

    public IActionResult Series() => Json(new
    {
        report = new { months = new[] { "May", "June" }, lines = new[] { new { label = "Sales", data = new[] { 4, 7 } } } }
    });

    public IActionResult Search(string q) => Json(new[] { new { value = q, text = q } });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Confirm([FromBody] Confirmation input) =>
        Json(new { valid = input?.Value == "SAVE" });

    public record Confirmation(string Value);
}
