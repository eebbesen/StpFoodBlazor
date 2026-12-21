using AngleSharp.Common;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;
using StpFoodBlazor.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace StpFoodBlazorTest.Services
{
    public class HttpHolidayServiceTests
    {
        private readonly ILogger<HttpHolidayService> _logger;
        private readonly IMemoryCache _memoryCache;
        private readonly HttpHolidayService _service;
        private readonly MockHttpMessageHandler _messageHandlerMock;
        private readonly TestTimeService _timeService = new();
        private static readonly string URL_BASE = Environment.GetEnvironmentVariable("APPCONFIG__HOLIDAYURL") ?? "http://test-holiday-url";
        private static readonly string URL_TODAY = URL_BASE + "/today/";
        private static readonly string URL_RANGE = URL_BASE + "/range/?startDate=10-01&endDate=10-02";
        private static readonly string HOLIDAY_DATA = @"
            {
                ""2023-10-01"": [
                    ""National Homemade Cookies Day""
                ],
                ""2023-10-02"": [
                    ""National Fried Scallops Day""
                ]
            }";

        public HttpHolidayServiceTests()
        {
            _logger = Substitute.For<ILogger<HttpHolidayService>>();
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _messageHandlerMock = new MockHttpMessageHandler();
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["APPCONFIG:HOLIDAYURL"] = URL_BASE,
                    ["CacheDuration:HolidaysMinutes"] = "400"
                })
                .Build();
            _service = new HttpHolidayService(_memoryCache, new HttpClient(_messageHandlerMock), _logger, config, _timeService);
        }

        [Fact]
        public async Task TodayAndRange_ShouldBeCachedSeparately()
        {
            var todayResult = GetFixtureContent(1);
            var rangeResult = GetFixtureContent();
            _messageHandlerMock.SetResponse(URL_TODAY, new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(todayResult)
            });
            _messageHandlerMock.SetResponse(URL_RANGE, new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(rangeResult)
            });

            await _service.GetHolidaysRangeAsync("10-01", "10-02");
            var today = await _service.GetTodaysHolidaysAsync();

            // A second range request must come from the cache, not today's data or the API
            _messageHandlerMock.SetResponse(URL_RANGE, new HttpResponseMessage(HttpStatusCode.InternalServerError));
            var range = await _service.GetHolidaysRangeAsync("10-01", "10-02");

            Assert.Equal(todayResult, today);
            Assert.Equal(rangeResult, range);
        }

        [Fact]
        public async Task DifferentRanges_ShouldBeCachedSeparately()
        {
            _memoryCache.Set(CacheKeys.HolidaysRange("10-01", "10-02"), GetFixtureContent());

            var otherRange = await _service.GetHolidaysRangeAsync("10-01", "10-01");

            // Not served the cached 10-01 to 10-02 entry; the API isn't set up for this range
            Assert.Empty(otherRange);
        }

        [Fact]
        public async Task GetTodaysHolidaysAsync_ShouldCacheUnderTodaysCentralDate()
        {
            _timeService.CurrentDate = new DateTime(2026, 12, 20);
            _messageHandlerMock.SetResponse(URL_TODAY, new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(GetFixtureContent(1))
            });

            await _service.GetTodaysHolidaysAsync();

            Assert.True(_memoryCache.TryGetValue(CacheKeys.HolidaysToday("12-20"), out _));
        }

        [Fact]
        public void GetExpiry_ShouldEndAtMidnightCentral_WhenMidnightIsSooner()
        {
            _timeService.UtcNow = new DateTimeOffset(2026, 12, 21, 5, 30, 0, TimeSpan.Zero);
            _timeService.NextMidnight = new DateTimeOffset(2026, 12, 21, 6, 0, 0, TimeSpan.Zero);

            Assert.Equal(TimeSpan.FromMinutes(30), _service.GetExpiry());
        }

        [Fact]
        public void GetExpiry_ShouldUseConfiguredDuration_WhenMidnightIsLater()
        {
            _timeService.UtcNow = new DateTimeOffset(2026, 12, 21, 6, 0, 0, TimeSpan.Zero);
            _timeService.NextMidnight = new DateTimeOffset(2026, 12, 22, 6, 0, 0, TimeSpan.Zero);

            Assert.Equal(TimeSpan.FromMinutes(400), _service.GetExpiry());
        }

        [Fact]
        public void GetExpiry_ShouldStayPositive_WhenMidnightHasPassed()
        {
            _timeService.UtcNow = new DateTimeOffset(2026, 12, 21, 6, 0, 0, TimeSpan.Zero);
            _timeService.NextMidnight = _timeService.UtcNow;

            Assert.Equal(TimeSpan.FromSeconds(1), _service.GetExpiry());
        }

        [Fact]
        public async Task GetTodaysHolidaysAsync_ShouldReturnHolidays_WhenApiReturnsData()
        {
            var expectedResult = GetFixtureContent(1);
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(expectedResult)
            };

            _messageHandlerMock.SetResponse(URL_TODAY, response);

            var result = await _service.GetTodaysHolidaysAsync();

            Assert.NotNull(result);
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public async Task GetTodaysHolidaysAsync_ShouldReturnCachedHolidays_WhenCacheReturnsData()
        {
            var expectedResult = GetFixtureContent(1);

            Dictionary<string, string[]> cachedHolidays = expectedResult.First().Value.ToDictionary(k => k, v => new[] { v });
            _memoryCache.Set(CacheKeys.HolidaysToday(_timeService.GetCurrentDate().ToString("MM-dd")), cachedHolidays, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(400)
            });

            var result = await _service.GetTodaysHolidaysAsync();

            Assert.Single(result);
            Assert.Equal(expectedResult.First().Value, result.First().Value);
        }

        [Fact]
        public async Task GetTodaysHolidaysAsync_ShouldReturnEmptyDictionary_WhenApiReturnsNull()
        {
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create((string[]?)null)
            };

            _messageHandlerMock.SetResponse(URL_TODAY, response);

            var result = await _service.GetTodaysHolidaysAsync();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetTodaysHolidaysAsync_ShouldReturnEmptyDictionary_WhenApiThrowsException()
        {
            _messageHandlerMock.SetResponse(URL_TODAY, new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Content = new StringContent("Test exception")
            });

            var result = await _service.GetTodaysHolidaysAsync();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetHolidaysRangeAsync_ShouldReturnHolidays_WhenApiReturnsData()
        {
            var expectedResult = GetFixtureContent();
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create(expectedResult)
            };

            _messageHandlerMock.SetResponse(URL_RANGE, response);

            var result = await _service.GetHolidaysRangeAsync("10-01", "10-02");

            Assert.NotNull(result);
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public async Task GetHolidaysRangeAsync_ShouldReturnCachedHolidays_WhenCacheReturnsData()
        {
            var expectedResult = GetFixtureContent(1);

            Dictionary<string, string[]> cachedHolidays = expectedResult;

            _memoryCache.Set(CacheKeys.HolidaysRange("10-01", "10-02"), cachedHolidays, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(400)
            });

            var result = await _service.GetHolidaysRangeAsync("10-01", "10-02");

            Assert.Single(result);
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public async Task GetHolidaysRangeAsync_ShouldReturnEmptyDictionary_WhenApiReturnsNull()
        {
            var response = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = JsonContent.Create((string[]?)null)
            };

            _messageHandlerMock.SetResponse(URL_RANGE, response);

            var result = await _service.GetHolidaysRangeAsync("10-01", "10-02");

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetHolidaysRangeAsync_ShouldReturnEmptyDictionary_WhenApiThrowsException()
        {
            _messageHandlerMock.SetResponse(URL_RANGE, new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Content = new StringContent("Test exception")
            });

            var result = await _service.GetHolidaysRangeAsync("10-01", "10-02");

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        private static Dictionary<string, string[]> GetFixtureContent(int limit = -1)
        {
            var holidays = JsonSerializer.Deserialize<Dictionary<string, string[]>>(HOLIDAY_DATA) ?? throw new InvalidOperationException("Deserialization resulted in a null value.");

            if (limit > -1)
            {
                return holidays.Take(limit).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            }

            return holidays;
        }
    }
}
