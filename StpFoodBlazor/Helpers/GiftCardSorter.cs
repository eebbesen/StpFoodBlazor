using StpFoodBlazor.Models;

namespace StpFoodBlazor.Helpers
{
    public enum GiftCardSortBy
    {
        NameThenDeal,
        EndDateThenNameThenDeal
    }

    public static class GiftCardSorter
    {
        public static GiftCard[] Sort(GiftCard[] giftcards, GiftCardSortBy sortBy = GiftCardSortBy.NameThenDeal)
        {
            return sortBy switch
            {
                GiftCardSortBy.EndDateThenNameThenDeal =>
                    [.. giftcards.OrderBy(giftcard => giftcard.EndDate ?? DateOnly.MaxValue)
                        .ThenBy(giftcard => giftcard.Name)
                        .ThenBy(giftcard => giftcard.Deal)],
                _ =>
                    [.. giftcards.OrderBy(giftcard => giftcard.Name)
                        .ThenBy(giftcard => giftcard.Deal)]
            };
        }
    }
}
