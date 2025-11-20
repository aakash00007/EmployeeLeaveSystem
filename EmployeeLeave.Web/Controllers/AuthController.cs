using Microsoft.AspNetCore.Mvc;

namespace EmployeeLeave.Web.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
