using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using StpFoodBlazor.Helpers;

namespace StpFoodBlazorTest.Helpers
{
    public partial class HelperTest
    {
        private static readonly string DATE_DASH_FORMAT = "MM-dd";
        private static readonly string DATE_SLASH_FORMAT = "MM/dd";

        private readonly Dictionary<string, string[]> holidays = new Dictionary<string, string[]>
        {
            { DateTime.Now.ToString(DATE_DASH_FORMAT), new[] { "Make Lunch Count Day", "National Peach Cobbler Day" } },
            { DateTime.Now.AddDays(1).ToString(DATE_DASH_FORMAT), new[] { "McDonald's Day", "National Glazed Spiral Ham Day" } }
        };

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void GetUrl_WithNullTabName_ThrowsArgumentNullException(string? tabName)
        {
            var exception = Assert.Throws<ArgumentException>(() => Helper.GetUrl(tabName));
            Assert.Contains("tabName cannot be empty.", exception.Message);
        }

        [Theory]
        [InlineData("Deals")]
        [InlineData("GiftCards")]
        public void GetUrl_WithPredefinedTabs_ReturnsCorrectUrls(string tabName)
        {
            string sheetId = Environment.GetEnvironmentVariable("APPCONFIG__SHEETID") ?? string.Empty;
            string sheetsUrl = Environment.GetEnvironmentVariable("APPCONFIG__SHEETSURL") ?? string.Empty;
            string expectedUrl = $"{sheetsUrl}/?sheet_id={sheetId}&tab_name={tabName}";

            string result = Helper.GetUrl(tabName);

            Assert.Equal(expectedUrl, result);
        }

        [Fact]
        public void GetVersion()
        {
            string version = Helper.GetVersion();
            var match = MyRegex().Match(version);
            Assert.True(match.Success, $"Version '{version}' could not be parsed into parts");
        }

        [Theory]
        [InlineData("0.11.0+804bab6c0a5f7c6d1b2e3f4a5b6c7d8e9f0a1b2c")]
        [InlineData("0.11.1-alpha.0.3+804bab6c0a5f7c6d1b2e3f4a5b6c7d8e9f0a1b2c")]
        [InlineData("1.0.0-rc.1+804bab6c0a5f7c6d1b2e3f4a5b6c7d8e9f0a1b2c")]
        public void VersionRegex_ShouldAcceptMinVerVersions(string version)
        {
            Assert.Matches(MyRegex(), version);
        }

        [Theory]
        [InlineData("0.11+804bab6c0a5f7c6d1b2e3f4a5b6c7d8e9f0a1b2c")]
        [InlineData("0.11.0")]
        [InlineData("0.11.0-+804bab6c0a5f7c6d1b2e3f4a5b6c7d8e9f0a1b2c")]
        public void VersionRegex_ShouldRejectMalformedVersions(string version)
        {
            Assert.DoesNotMatch(MyRegex(), version);
        }

        [Fact]
        public void GetVersion_WithRenderGitCommit_UsesRenderGitCommit()
        {
            const string renderSha = "1234567890abcdef1234567890abcdef12345678";
            string? originalRenderSha = Environment.GetEnvironmentVariable("RENDER_GIT_COMMIT");
            string? originalGithubSha = Environment.GetEnvironmentVariable("GITHUB_SHA");
            string? originalSourceVersion = Environment.GetEnvironmentVariable("SOURCE_VERSION");

            try
            {
                Environment.SetEnvironmentVariable("RENDER_GIT_COMMIT", renderSha);
                Environment.SetEnvironmentVariable("GITHUB_SHA", null);
                Environment.SetEnvironmentVariable("SOURCE_VERSION", null);

                string version = Helper.GetVersion();
                string baseVersion = version.Split('+')[0];

                Assert.Equal($"{baseVersion}+{renderSha}", version);
            }
            finally
            {
                Environment.SetEnvironmentVariable("RENDER_GIT_COMMIT", originalRenderSha);
                Environment.SetEnvironmentVariable("GITHUB_SHA", originalGithubSha);
                Environment.SetEnvironmentVariable("SOURCE_VERSION", originalSourceVersion);
            }
        }

        // MinVer gives a semantic version from the latest git tag, e.g. 0.11.0 on a tagged commit
        // or 0.11.1-alpha.0.3 three commits later; the SDK appends +<commit sha>
        [GeneratedRegex(@"^(\d+\.\d+\.\d+)(-[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*)?\+([a-f0-9]{40})$")]
        private static partial Regex MyRegex();

        [Fact]
        public void BuildHolidayStrings_WithNullOrEmptyHolidays_ReturnsEmptyArray()
        {
            var result = Helper.BuildHolidayStrings(null!, DateTime.Now.Date);
            Assert.Empty(result);

            result = Helper.BuildHolidayStrings([], DateTime.Now.Date);
            Assert.Empty(result);
        }

        [Fact]
        public void BuildHolidayStrings_WithHoliday()
        {
            var holiday = new Dictionary<string, string[]>
                { { DateTime.Now.ToString(DATE_DASH_FORMAT), ["National Burrito Day"] } };

            var result = Helper.BuildHolidayStrings(holiday, DateTime.Now.Date);
            Assert.Equal("Today", result[0].DateText);
            Assert.Equal("National Burrito Day", result[0].HolidayNames);
        }

        [Fact]
        public void BuildHolidayStrings_WithHolidays()
        {
            var today = DateTime.Now;
            holidays.Add(today.AddDays(2).ToString(DATE_DASH_FORMAT), ["National Gyro Day"]);

            var result = Helper.BuildHolidayStrings(holidays, today.Date);

            Assert.Equal("Today", result[0].DateText);
            Assert.Equal("Make Lunch Count Day, National Peach Cobbler Day", result[0].HolidayNames);

            Assert.Equal(today.AddDays(1).ToString(DATE_SLASH_FORMAT), result[1].DateText);
            Assert.Equal("McDonald's Day, National Glazed Spiral Ham Day", result[1].HolidayNames);

            Assert.Equal(today.AddDays(2).ToString(DATE_SLASH_FORMAT), result[2].DateText);
            Assert.Equal("National Gyro Day", result[2].HolidayNames);
        }

        [Fact]
        public void GetHolidayBannerRange_ShouldCoverTodayAndTheNextTwoDays()
        {
            Assert.Equal(("12-20", "12-22"), Helper.GetHolidayBannerRange(new DateTime(2026, 12, 20)));
            Assert.Equal(("12-30", "01-01"), Helper.GetHolidayBannerRange(new DateTime(2026, 12, 30, 23, 0, 0)));
        }

        [Fact]
        public void BuildHolidayStrings_ShouldLabelTodayFromTheDateGiven()
        {
            var holidays = new Dictionary<string, string[]>
            {
                { "2026-12-20", ["National Sangria Day"] },
                { "2026-12-21", ["National French Fried Shrimp Day"] }
            };

            var result = Helper.BuildHolidayStrings(holidays, new DateTime(2026, 12, 21));

            Assert.Equal("12/20", result[0].DateText);
            Assert.Equal("Today", result[1].DateText);
        }
    }
}
