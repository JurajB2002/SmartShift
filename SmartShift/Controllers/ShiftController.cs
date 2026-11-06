using Microsoft.AspNetCore.Mvc;

namespace SmartShift.Controllers
{
    public class ShiftController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
