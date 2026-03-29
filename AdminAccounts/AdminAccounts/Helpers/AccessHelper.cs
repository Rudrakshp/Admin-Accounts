using AdminAccounts.Models;

namespace AdminAccounts.Helpers
{
    public static class AccessHelper
    {
        public static bool HasAccess(this HttpContext context, string menuKey)
        {
            var menusJson = context.Session.GetString("UserMenu");
            if (string.IsNullOrEmpty(menusJson)) return false;

            var menus = System.Text.Json.JsonSerializer.Deserialize<List<MenuMaster>>(menusJson);
            if (menus == null) return false;

            return menus.Any(m => m.Menu_Key == menuKey && m.IsActive);
        }
    }
}
