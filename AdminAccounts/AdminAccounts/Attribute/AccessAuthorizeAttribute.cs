using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AdminAccounts.Helpers;

namespace AdminAccounts.Attribute
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class AccessAuthorizeAttribute : System.Attribute, IAsyncActionFilter
    {
        private readonly string _menuKey;

        public AccessAuthorizeAttribute(string menuKey)
        {
            _menuKey = menuKey;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;

            // Check if user has access
            if (!httpContext.HasAccess(_menuKey))
            {
                context.Result = new NotFoundResult();
                return;
            }

            await next();
        }
    }
}
