using System.Globalization;
using System.Reflection;
using System.Text;

namespace StpFoodBlazor.Helpers
{
    public class HolidayDisplay
    {
        public string DateText { get; set; } = string.Empty;
        public string HolidayNames { get; set; } = string.Empty;
    }

    public static class Helper
    {
        private const string DATE_DASH_FORMAT = "MM-dd";
        private const string DATE_FULL_DASH_FORMAT = "yyyy-MM-dd";
        private const string DATE_SLASH_FORMAT = "MM/dd";
        private static readonly string[] CommitShaVariableNames = ["RENDER_GIT_COMMIT", "GITHUB_SHA", "SOURCE_VERSION"];

        public static string GetVersion()
        {
            var attribute = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            var version = attribute?.InformationalVersion ?? string.Empty;

            foreach (var variableName in CommitShaVariableNames)
            {
                var commitSha = Environment.GetEnvironmentVariable(variableName);
                if (!string.IsNullOrWhiteSpace(commitSha))
                {
                    var baseVersion = version.Split('+')[0];
                    return $"{baseVersion}+{commitSha.Trim()}";
                }
            }

            return version;
        }

        public const string DEFAULT_SHEET_ID_VARIABLE = "APPCONFIG__SHEETID";
        public static string GetUrl(string? tabName, string sheetIdVariable = DEFAULT_SHEET_ID_VARIABLE)
        {
            if (string.IsNullOrEmpty(tabName))
            {
                throw new ArgumentException("tabName cannot be empty.", nameof(tabName));
            }

            string? sheetId = Environment.GetEnvironmentVariable(sheetIdVariable);
            string? sheetsUrl = Environment.GetEnvironmentVariable("APPCONFIG__SHEETSURL");

            return $"{sheetsUrl}/?sheet_id={sheetId}&tab_name={tabName}";
        }

        // The food day banner shows today and the next two days, as MM-dd for feastival's range endpoint
        public static (string StartDate, string EndDate) GetHolidayBannerRange(DateTime today) =>
            (today.ToString(DATE_DASH_FORMAT, CultureInfo.InvariantCulture),
                today.AddDays(2).ToString(DATE_DASH_FORMAT, CultureInfo.InvariantCulture));

        // today is the current date in Central time, from ITimeService.GetCurrentDate()
        public static HolidayDisplay[] BuildHolidayStrings(Dictionary<string, string[]> holidays, DateTime today)
        {
            if (holidays == null || holidays.Count == 0)
            {
                return [];
            }

            var holidayDisplays = new List<HolidayDisplay>();

            var sortedHolidays = holidays
                .OrderBy(h => ResolveSortDate(h.Key, today.Date))
                .ToArray();

            foreach (var holiday in sortedHolidays)
            {
                var parsed = DateTime.Parse(holiday.Key, CultureInfo.InvariantCulture);
                var isToday = parsed.ToString(DATE_DASH_FORMAT, CultureInfo.InvariantCulture)
                    .Equals(today.ToString(DATE_DASH_FORMAT, CultureInfo.InvariantCulture));

                var holidayDisplay = new HolidayDisplay
                {
                    DateText = isToday ? "Today" : parsed.ToString(DATE_SLASH_FORMAT, CultureInfo.InvariantCulture),
                    HolidayNames = string.Join(", ", holiday.Value)
                };

                holidayDisplays.Add(holidayDisplay);
            }

            return [.. holidayDisplays];
        }

        private static DateTime ResolveSortDate(string key, DateTime today)
        {
            if (DateTime.TryParseExact(key, DATE_DASH_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out var monthDayOnly))
            {
                var resolved = new DateTime(today.Year, monthDayOnly.Month, monthDayOnly.Day);
                return resolved < today ? resolved.AddYears(1) : resolved;
            }

            if (DateTime.TryParseExact(key, DATE_FULL_DASH_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fullDate))
            {
                return fullDate;
            }

            return DateTime.Parse(key, CultureInfo.InvariantCulture);
        }
    }
}
