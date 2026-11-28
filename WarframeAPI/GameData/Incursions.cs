using System;

namespace WarframeAPI.GameData
{
    public record Incursions(
        string Id,
        DateTime Activation,
        DateTime Expiry
    );
}