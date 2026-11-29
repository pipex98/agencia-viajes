namespace AgenciaViajes.Application.Utils
{
    public class TimeZoneInfoUtils
    {
        public static string ConvertTimeBySystemTimeZoneId()
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId
            (DateTimeOffset.UtcNow, "America/Bogota").ToString("yyyyMM");
        }
    }
}
