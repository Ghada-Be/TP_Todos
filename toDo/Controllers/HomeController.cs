using Microsoft.AspNetCore.Mvc;

namespace toDo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string login)
        {
            if (string.IsNullOrEmpty(login))
                return View();

            HttpContext.Session.SetString("login", login);
            return RedirectToAction("Index", "toDo");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
