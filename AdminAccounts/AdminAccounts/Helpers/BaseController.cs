using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdminAccounts.Helpers
{
    public class BaseController : Controller
    {
        protected int? GetDepartmentId()
        {
            var departmentIdStr = HttpContext.Session.GetString("DepartmentId");
            if (int.TryParse(departmentIdStr, out int departmentId))
            {
                return departmentId;
            }
            return null;
        }

        protected int GetRequiredDepartmentId()
        {
            var departmentId = GetDepartmentId();
            if (!departmentId.HasValue)
            {
                throw new UnauthorizedAccessException("Department ID not found in session");
            }
            return departmentId.Value;
        }

        protected string GetUsername()
        {
            return HttpContext.Session.GetString("Username") ?? "System";
        }

        protected string GetUserRole()
        {
            return HttpContext.Session.GetString("Role") ?? "System";
        }

        protected bool IsAdmin()
        {
            return (HttpContext.Session.GetString("Role") ?? "System") == "admin";
        }

    }
}
