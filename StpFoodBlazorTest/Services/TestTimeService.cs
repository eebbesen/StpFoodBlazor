using StpFoodBlazor.Services;
using System;

namespace StpFoodBlazorTest.Services
{
    public class TestTimeService : ITimeService
    {
        public string? DayOfWeek { get; set; } = DateTime.Today.DayOfWeek.ToString();
        public DateTime? CurrentDate { get; set; } = DateTime.Now.Date;
        public DateTimeOffset UtcNow { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? NextMidnight { get; set; }

        public string GetDayOfWeek()
        {
            return DayOfWeek ?? string.Empty;
        }

        public DateTime GetCurrentDate()
        {
            return CurrentDate ?? DateTime.Now.Date;
        }

        public DateTimeOffset GetNextMidnight()
        {
            return NextMidnight ?? UtcNow.AddDays(1);
        }

        public DateTimeOffset GetUtcNow()
        {
            return UtcNow;
        }
    }

    // Returns a fixed instant so tests can control what "now" is
    public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
