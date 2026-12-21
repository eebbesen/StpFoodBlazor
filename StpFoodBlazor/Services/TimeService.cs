namespace StpFoodBlazor.Services
{
    public class TimeService(TimeProvider timeProvider) : ITimeService
    {
        // Prefer the IANA id; fall back to the Windows id on hosts without ICU time zone data
        private static readonly TimeZoneInfo CentralTimeZone =
            TimeZoneInfo.TryFindSystemTimeZoneById("America/Chicago", out var timeZone)
                ? timeZone
                : TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");

        private DateTimeOffset GetCentralNow() =>
            TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), CentralTimeZone);

        public string GetDayOfWeek() => GetCentralNow().DayOfWeek.ToString();

        public DateTime GetCurrentDate() => GetCentralNow().Date;

        public DateTimeOffset GetNextMidnight()
        {
            var tomorrow = GetCurrentDate().AddDays(1);
            return new DateTimeOffset(tomorrow, CentralTimeZone.GetUtcOffset(tomorrow));
        }

        public DateTimeOffset GetUtcNow() => timeProvider.GetUtcNow();
    }
}
