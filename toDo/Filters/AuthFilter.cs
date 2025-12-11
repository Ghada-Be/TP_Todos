using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace toDo.Filters
{
    public class AuthFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var login = context.HttpContext.Session.GetString("login");
            if (string.IsNullOrEmpty(login))
            {
                context.Result = new RedirectToActionResult("Login", "Home", null);
            }
        }
    }
}
