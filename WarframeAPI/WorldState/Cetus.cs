using WarframeAPI.Base;

namespace WarframeAPI.WorldState
{
    public record Cetus(
        string Id,
        System.DateTime Activation,
        System.DateTime Expiry,
        string TimeLeft,
        bool IsDay,
        string State,
        bool IsCetus,
        string ShortString
    ) : WorldBase(Id, Activation, Expiry, TimeLeft);
}