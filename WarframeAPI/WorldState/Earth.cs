using WarframeAPI.Base;

namespace WarframeAPI.WorldState
{
    public record Earth(
        string Id,
        System.DateTime Activation,
        System.DateTime Expiry,
        string TimeLeft,
        bool IsDay,
        string State
    ) : WorldBase(Id, Activation, Expiry, TimeLeft);
}