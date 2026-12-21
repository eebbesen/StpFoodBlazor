using StpFoodBlazor.Helpers;

namespace StpFoodBlazor.Services
{
    public class CacheRefreshService(
        HttpDealService dealService,
        HttpSnelrandDealService snelrandDealService,
        HttpGiftCardService giftCardService,
        HttpHolidayService holidayService,
        ITimeService timeService,
        ILogger<CacheRefreshService> logger) : ICacheRefreshService
    {
        public async Task RefreshAsync(string[] keys)
        {
            foreach (var key in keys)
            {
                try
                {
                    switch (key)
                    {
                        case CacheKeys.Deals:
                            await dealService.GetDealsAsync();
                            break;
                        case CacheKeys.DealsSnelrand:
                            await snelrandDealService.GetDealsAsync();
                            break;
                        case CacheKeys.GiftCards:
                            await giftCardService.GetGiftCardsAsync();
                            break;
                        case CacheKeys.Holidays:
                            // Warm the range the site's banner asks for
                            var (startDate, endDate) = Helper.GetHolidayBannerRange(timeService.GetCurrentDate());
                            await holidayService.GetHolidaysRangeAsync(startDate, endDate);
                            break;
                    }
                    logger.LogInformation("Cache refreshed for key '{Key}'.", key);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Cache refresh failed for key '{Key}'.", key);
                }
            }
        }
    }
}
