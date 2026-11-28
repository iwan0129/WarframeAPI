using System;

namespace WarframeAPI.GameData
{
    public record FlashSale(
        string Id,
        string Item,
        DateTime Expiry,
        DateTime Activation,
        int Discount,
        int RegularOverride,
        int PremiumOverride,
        bool IsShownInMarket,
        bool IsFeatured,
        bool IsPopular,
        bool Expired,
        string ETA
    );
}
