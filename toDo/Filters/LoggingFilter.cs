using Microsoft.AspNetCore.Mvc.Filters;
using System.IO;

namespace toDo.Filters
{
    public class LoggingFilter : Attribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context) { }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var login = context.HttpContext.Session.GetString("login") ?? "anonyme";
            var controller = context.RouteData.Values["controller"];
            var action = context.RouteData.Values["action"];
            var ligne = $"{DateTime.Now} ; {login} ; {controller} ; {action}";

            var path = Path.Combine(Directory.GetCurrentDirectory(), "journal.txt");
            File.AppendAllText(path, ligne + "\n");
        }
    }
}
