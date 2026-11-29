using System.Globalization;
using System.Text.Json.Serialization;

namespace StpFoodBlazor.Models
{
    public class GiftCard
    {
        private static readonly string[] SupportedDateFormats = ["M/d/yyyy", "MM/dd/yyyy", "yyyy-MM-dd"];

        public string? Deal { get; set; }

        [JsonPropertyName("Start Date")]
        public string? Start { get; set; }
        [JsonPropertyName("End Date")]
        public string? End { get; set; }
        [JsonIgnore]
        public DateOnly? EndDate =>
            DateOnly.TryParseExact(End, SupportedDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate)
                ? endDate
                : null;
        public string? Name { get; set; }
        public string? Terms { get; set; }
        public string? URL { get; set; }
    }
}
