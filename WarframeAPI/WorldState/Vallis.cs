using WarframeAPI.Base;

namespace WarframeAPI.WorldState
{
    public record Vallis(
        string Id,
        System.DateTime Activation,
        System.DateTime Expiry,
        string TimeLeft,
        bool IsWarm,
        string State,
        string ShortString
    ) : WorldBase(Id, Activation, Expiry, TimeLeft);
}