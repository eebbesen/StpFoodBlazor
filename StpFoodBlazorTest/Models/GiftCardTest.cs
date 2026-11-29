using System;
using StpFoodBlazor.Models;

namespace StpFoodBlazorTest.Models
{
    public class GiftCardTest
    {
        [Theory]
        [InlineData("12/02/2024", 2024, 12, 2)]
        [InlineData("1/9/2026", 2026, 1, 9)]
        [InlineData("2026-11-29", 2026, 11, 29)]
        public void EndDate_ParsesSupportedFormats(string endDateString, int year, int month, int day)
        {
            var giftCard = new GiftCard
            {
                End = endDateString
            };

            Assert.Equal(new DateOnly(year, month, day), giftCard.EndDate);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("not-a-date")]
        public void EndDate_ReturnsNullWhenInvalid(string? endDateString)
        {
            var giftCard = new GiftCard
            {
                End = endDateString
            };

            Assert.Null(giftCard.EndDate);
        }
    }
}
