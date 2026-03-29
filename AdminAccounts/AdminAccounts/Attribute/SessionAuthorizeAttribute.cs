using AdminAccounts.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdminAccounts.Attribute
{
    public class SessionAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var UserId = session.GetString("UserId");
            if (string.IsNullOrEmpty(UserId))
            {
                context.Result = new RedirectResult($"/Auth/Login");
                return;
            }
            // Check last activity
            var lastActivity = session.GetString("LastActivity");
            if (lastActivity != null && DateTime.TryParse(lastActivity, out var lastActiveTime))
            {
                if (DateTimeHelper.GetIndiaStandardTime() - lastActiveTime > TimeSpan.FromMinutes(60))
                {
                    context.Result = new RedirectResult($"/Auth/Login");
                    return;
                }
            }

            // Update last activity time
            session.SetString("LastActivity", DateTimeHelper.GetIndiaStandardTime().ToString());

            base.OnActionExecuting(context);
        }
    }
}
