using Microsoft.AspNetCore.Mvc;

namespace WebApplication5.areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
