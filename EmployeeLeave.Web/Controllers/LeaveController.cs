using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeave.Web.Controllers
{
    public class LeaveController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
