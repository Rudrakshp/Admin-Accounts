using System.Text.Json;

namespace AdminAccounts.Helpers
{
    public static class SessionHelper
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonSerializer.Deserialize<T>(value);
        }

        public static int? GetUserId(this ISession session)
        {
            return session.GetInt32("UserId");
        }

        public static void SetUserId(this ISession session, int userId)
        {
            session.SetInt32("UserId", userId);
        }

        public static string GetUsername(this ISession session)
        {
            return session.GetString("Username");
        }

        public static void SetUsername(this ISession session, string username)
        {
            session.SetString("Username", username);
        }

        public static string GetUserRole(this ISession session)
        {
            return session.GetString("UserRole");
        }

        public static void SetUserRole(this ISession session, string role)
        {
            session.SetString("UserRole", role);
        }

        public static bool IsLoggedIn(this ISession session)
        {
            return session.GetUserId().HasValue;
        }

        public static void ClearSession(this ISession session)
        {
            session.Clear();
        }
    }
}
