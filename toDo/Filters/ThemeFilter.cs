using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace toDo.Filters
{
    public class ThemeFilter : Attribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var cookie = context.HttpContext.Request.Cookies["theme"] ?? "light";

            if (context.Controller is Controller c)
                c.ViewBag.Theme = cookie;
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
