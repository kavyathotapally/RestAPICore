namespace Common
{
    public class Utils
    {
        public static DateTime getCurrentIstTime(TimeProvider timeProvider)
        {
            return timeProvider.GetUtcNow().UtcDateTime + new TimeSpan(5, 30, 0);
        }
    }
}
