using System.Globalization;
using StpFoodBlazor.Models;

namespace StpFoodBlazor.Helpers
{
    public class DealFilter
    {
        public DealEvent[]? Deals { get; set; }
        public string? Day { get; set; }
        public string? Name { get; set; }
        public bool? AlcoholOnly { get; set; }
        public bool? HappyHour { get; set; }
        public bool? Inclusive { get; set; }
        public bool StartInfinity { get; set; } = false;
        public bool OnlyStartInfinity { get; set; } = false;
        public bool EndInfinity { get; set; } = false;
        // The current date in Central time, from ITimeService.GetCurrentDate()
        public required DateTime Today { get; set; }

        public DealEvent[] Filter()
        {
            if (Deals == null)
            {
                return [];
            }

            DealEvent[] filteredDeals = Deals;

            filteredDeals = FilterByEndAndStartDates(filteredDeals, StartInfinity, EndInfinity, OnlyStartInfinity, Today);

            if (!string.IsNullOrWhiteSpace(Day))
            {
                filteredDeals = FilterByDay(filteredDeals, Day);
            }

            if (!string.IsNullOrWhiteSpace(Name))
            {
                filteredDeals = FilterByName(filteredDeals, Name);
            }

            if (AlcoholOnly.HasValue && AlcoholOnly.Value)
            {
                filteredDeals = FilterByAlcohol(filteredDeals, AlcoholOnly.Value);
            }

            if (HappyHour.HasValue)
            {
                filteredDeals = FilterByHappyHour(filteredDeals, HappyHour.Value, Inclusive ?? true);
            }

            return filteredDeals;
        }

        private static DealEvent[] FilterByDay(DealEvent[] deals, string day)
        {
            return [.. deals.Where(deal =>
               !string.IsNullOrWhiteSpace(deal.Day) &&
                deal.Day.Equals(day, StringComparison.OrdinalIgnoreCase)
            )];
        }

        private static DealEvent[] FilterByName(DealEvent[] deals, string name)
        {
            return [.. deals.Where(deal => deal.Name == name)];
        }

        private static DealEvent[] FilterByAlcohol(DealEvent[] deals, bool alcoholOnly)
        {
            if (alcoholOnly)
            {
                return [.. deals.Where(deal => !string.IsNullOrWhiteSpace(deal.Alcohol))];
            }

            return [.. deals.Where(deal => string.IsNullOrWhiteSpace(deal.Alcohol))];
        }

        // Need to convert column header with space to model attribute without one
        private static DealEvent[] FilterByHappyHour(DealEvent[] deals, bool happyHour, bool inclusive)
        {
            if (happyHour)
            {
                if (inclusive)
                {
                    return deals;
                }
                return [.. deals.Where(deal =>
                    deal.HappyHour != null && deal.HappyHour.Trim() != "")];
            }

            return [.. deals.Where(deal =>
                    deal.HappyHour == null || deal.HappyHour.Trim() == "")];
        }

        private static DealEvent[] FilterByEndAndStartDates(
            DealEvent[] deals,
            bool startInfinity,
            bool endInfinity,
            bool onlyStartInfinity,
            DateTime today)
        {
            var now = today.Date;

            if (onlyStartInfinity)
            {
                return [.. deals.Where(deal =>
                    !string.IsNullOrEmpty(deal.Start) &&
                    DateTime.TryParse(deal.Start, CultureInfo.InvariantCulture, DateTimeStyles.None, out var s) &&
                    s >= now)];
            }

            return [.. deals.Where(deal =>
                (endInfinity ||
                    string.IsNullOrEmpty(deal.End) ||
                    !DateTime.TryParse(deal.End, CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate) ||
                    endDate >= now) &&
                (string.IsNullOrEmpty(deal.Start) ||
                    !DateTime.TryParse(deal.Start, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) ||
                    (startInfinity ? startDate >= now : startDate <= now))
            )];
        }
    }
}
