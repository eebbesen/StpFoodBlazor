using Microsoft.Extensions.Caching.Memory;
using StpFoodBlazor.Helpers;

namespace StpFoodBlazor.Services
{
    public class HttpSnelrandDealService(
        IMemoryCache memoryCache,
        HttpClient httpClient,
        ILogger<HttpSnelrandDealService> logger,
        IConfiguration config) : HttpSheetDealService(
            memoryCache,
            httpClient,
            logger,
            CacheKeys.DealsSnelrand,
            Helper.GetUrl("deals_snelrand"),
            TimeSpan.FromMinutes(config.GetValue<int>("CacheDuration:DealsSnelrandMinutes", 200))), ISnelrandDealService
    {
    }
}
