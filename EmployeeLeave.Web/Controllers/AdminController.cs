using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeave.Web.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
