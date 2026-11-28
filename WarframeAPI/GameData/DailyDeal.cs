using System;

namespace WarframeAPI.GameData
{
    public record DailyDeal(
        string Item,
        DateTime Expiry,
        DateTime Activation,
        int OriginalPrice,
        int SalePrice,
        int Total,
        int Sold,
        string Id,
        string ETA,
        int Discount
    );
}