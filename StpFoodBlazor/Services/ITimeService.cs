namespace StpFoodBlazor.Services
{
    // All dates are in Central time (America/Chicago), where the site's restaurants are
    public interface ITimeService
    {
        public string GetDayOfWeek();

        public DateTime GetCurrentDate();

        // The instant the current Central day ends, for expiring date-based cache entries
        public DateTimeOffset GetNextMidnight();

        public DateTimeOffset GetUtcNow();
    }
}
