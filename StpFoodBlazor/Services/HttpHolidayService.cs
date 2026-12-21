using Microsoft.Extensions.Caching.Memory;
using StpFoodBlazor.Helpers;

namespace StpFoodBlazor.Services
{
    public class HttpHolidayService(
        IMemoryCache memoryCache,
        HttpClient httpClient,
        ILogger<HttpHolidayService> logger,
        IConfiguration config,
        ITimeService timeService) : IHolidayService
    {
        private readonly string _baseUrl = config["APPCONFIG:HOLIDAYURL"]
            ?? throw new InvalidOperationException("Configuration 'APPCONFIG:HOLIDAYURL' is not set.");
        private readonly TimeSpan _maxExpiry = TimeSpan.FromMinutes(config.GetValue<int>("CacheDuration:HolidaysMinutes", 400));

        // Food days change at midnight Central, so never keep them past then
        internal TimeSpan GetExpiry()
        {
            var untilMidnight = timeService.GetNextMidnight() - timeService.GetUtcNow();
            if (untilMidnight <= TimeSpan.Zero)
            {
                untilMidnight = TimeSpan.FromSeconds(1);
            }

            return untilMidnight < _maxExpiry ? untilMidnight : _maxExpiry;
        }

        public async Task<Dictionary<string, string[]>> GetTodaysHolidaysAsync() =>
            await memoryCache.GetOrFetchAsync(
                CacheKeys.HolidaysToday(timeService.GetCurrentDate().ToString("MM-dd", System.Globalization.CultureInfo.InvariantCulture)),
                () => httpClient.GetFromJsonAsync<Dictionary<string, string[]>>(_baseUrl + "/today/"),
                GetExpiry(),
                logger,
                []);

        public async Task<Dictionary<string, string[]>> GetHolidaysRangeAsync(string startDate, string endDate) =>
            await memoryCache.GetOrFetchAsync(
                CacheKeys.HolidaysRange(startDate, endDate),
                () => httpClient.GetFromJsonAsync<Dictionary<string, string[]>>($"{_baseUrl}/range/?startDate={startDate}&endDate={endDate}"),
                GetExpiry(),
                logger,
                []);
    }
}
