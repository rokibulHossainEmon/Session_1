using Microsoft.AspNetCore.Mvc;

namespace Session_1.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            var s = HttpContext.Session.GetString("Emon");
            ViewBag.Message = s;
            return View();
        }
    }
}
