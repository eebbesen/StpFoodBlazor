namespace StpFoodBlazor.Services
{
    public static class CacheKeys
    {
        public const string Deals = "deals";
        public const string DealsSnelrand = "deals_snelrand";
        public const string GiftCards = "giftcards";
        // Holidays is a group: each holiday request is cached under its own key in this group,
        // and invalidating "holidays" removes them all
        public const string Holidays = "holidays";

        public static readonly string[] SheetKeys = [Deals, DealsSnelrand, GiftCards, Holidays];

        public static string GroupMember(string group, string member) => $"{group}:{member}";

        public static string HolidaysToday(string monthDay) => GroupMember(Holidays, $"today:{monthDay}");

        public static string HolidaysRange(string startDate, string endDate) =>
            GroupMember(Holidays, $"range:{startDate}:{endDate}");
    }
}
