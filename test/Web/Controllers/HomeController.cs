using Microsoft.AspNetCore.Mvc;
using RazorKit.DataTables;
using RazorKit.Web.Test.Models;
using System.Diagnostics;

namespace RazorKit.Web.Test.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DataTables() => View();
        public IActionResult Release23() => View();
        
        public IActionResult SweetAlert2()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetDataResult(DataRequest request, AddData data)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (request.Start < 0 || request.Length < -1) return BadRequest("Invalid page bounds.");

            var list = new List<Person>
            {
                new Person { Id = 1, Name = "Jon Snow", Age = 29, Title = "Warrior", BirthDate = new DateOnly(2000, 1, 1) },
                new Person { Id = 2, Name = "Arya Stark", Age = 18, Title = "Assassin", BirthDate = new DateOnly(2004, 6, 15) },
            }.AsQueryable();

            var result = list.ToDataResult(request);

            return Json(result);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public class AddData
        {
            public string? Param1 { get; set; }
        }
    }
}
