using Microsoft.AspNetCore.Mvc;
using WebApp.Models; // Make sure this is your namespace for DashboardModel

namespace WebApp.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index(string username)
        {
            // Proper object initialization
            DashboardModel model = new DashboardModel
            {
                Username = username,
                TotalUsers = 25,
                TotalReports = 10
            };

            return View(model);
        }
    }
}