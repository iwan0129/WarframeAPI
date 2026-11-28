using WarframeAPI.Base;

namespace WarframeAPI.WorldState
{
    public record Cambion(
        string Id,
        System.DateTime Activation,
        System.DateTime Expiry,
        string TimeLeft,
        bool Active
    ) : WorldBase(Id, Activation, Expiry, TimeLeft);
}