using StpFoodBlazor.Services;
using System;
using System.Globalization;

namespace StpFoodBlazorTest.Services {

    public class TimeServiceTest {

        private static TimeService At(string utcNow) =>
            new(new FixedTimeProvider(DateTimeOffset.Parse(utcNow, CultureInfo.InvariantCulture)));

        [Theory]
        // 11:30 PM Sunday Dec 20 in Central (UTC-6) is already Monday in UTC
        [InlineData("2026-12-21T05:30:00Z", "2026-12-20", "Sunday")]
        // Midnight Central rolls over to Monday
        [InlineData("2026-12-21T06:00:00Z", "2026-12-21", "Monday")]
        // During daylight saving time Central is UTC-5
        [InlineData("2026-07-04T04:59:00Z", "2026-07-03", "Friday")]
        [InlineData("2026-07-04T05:00:00Z", "2026-07-04", "Saturday")]
        public void ShouldRollOverAtMidnightCentralTime(string utcNow, string expectedDate, string expectedDay) {
            var timeService = At(utcNow);

            Assert.Equal(DateTime.Parse(expectedDate, CultureInfo.InvariantCulture), timeService.GetCurrentDate());
            Assert.Equal(expectedDay, timeService.GetDayOfWeek());
        }

        [Fact]
        public void ShouldReturnDateWithoutTimeOfDay() {
            Assert.Equal(TimeSpan.Zero, At("2026-12-21T03:15:00Z").GetCurrentDate().TimeOfDay);
        }

        [Fact]
        public void ShouldStayOnNewYearsEveUntilMidnightCentral() {
            Assert.Equal(new DateTime(2026, 12, 31), At("2027-01-01T03:00:00Z").GetCurrentDate());
            Assert.Equal(new DateTime(2027, 1, 1), At("2027-01-01T06:00:00Z").GetCurrentDate());
        }

        [Theory]
        [InlineData("2026-12-21T05:30:00Z", "2026-12-21T06:00:00Z")]
        [InlineData("2026-12-21T06:00:00Z", "2026-12-22T06:00:00Z")]
        [InlineData("2026-07-04T03:00:00Z", "2026-07-04T05:00:00Z")]
        // The night daylight saving time starts, midnight is still UTC-6
        [InlineData("2026-03-08T03:00:00Z", "2026-03-08T06:00:00Z")]
        // The day daylight saving time starts, the next midnight is UTC-5
        [InlineData("2026-03-08T12:00:00Z", "2026-03-09T05:00:00Z")]
        public void ShouldReturnNextMidnightCentralTime(string utcNow, string expectedUtc) {
            var expected = DateTimeOffset.Parse(expectedUtc, CultureInfo.InvariantCulture);

            Assert.Equal(expected, At(utcNow).GetNextMidnight());
        }

        [Fact]
        public void ShouldReturnUtcNowFromTimeProvider() {
            var now = new DateTimeOffset(2026, 12, 21, 1, 2, 3, TimeSpan.Zero);

            Assert.Equal(now, new TimeService(new FixedTimeProvider(now)).GetUtcNow());
        }
    }
}
