using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

public class AccountController : Controller
{
    // Show login page
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // Handle login form
    [HttpPost]
    public IActionResult Login(LoginModel model)
    {
        if (model.Username == "admin" && model.Password == "123")
        {
            return RedirectToAction("Index", "Dashboard");
        }

        ViewBag.Error = "Invalid username or password";
        return View();
    }
}