using Microsoft.AspNetCore.Mvc;
using toDo.Filters;
using toDo.Services;
using toDo.ViewModels;
using toDo.Mappers;
using toDo.Models;

namespace toDo.Controllers
{
    [AuthFilter]
    [ThemeFilter]
    [LoggingFilter]
    public class toDoController : Controller
    {
        private readonly ISessionManagerService _session;

        public toDoController(ISessionManagerService session)
        {
            _session = session;
        }

        public IActionResult Index()
        {
            var list = _session.Load(HttpContext);
            return View(list);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(toDoAddVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var list = _session.Load(HttpContext);
            list.Add(TodoMapper.GetTodoFromtoDoVM(vm));
            _session.Save(list, HttpContext);

            return RedirectToAction("Index");
        }

        public IActionResult ChangeTheme(string theme)
        {
            Response.Cookies.Append("theme", theme);
            return RedirectToAction("Index");
        }
    }
}
