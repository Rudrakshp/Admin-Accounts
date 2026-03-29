namespace AdminAccounts.Helpers
{
    public class DateTimeHelper
    {
        public static DateTime GetIndiaStandardTime()
        {
            // Find the India Standard Time Zone and convert the current time to that time zone
            return TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
        }
    }
}
