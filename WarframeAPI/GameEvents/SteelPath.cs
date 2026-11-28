using System;
using WarframeAPI.GameData;

namespace WarframeAPI.GameEvents
{
    public record SteelPath(
        DateTime Activation,
        DateTime Expiry,
        SteelPathItem CurrentReward,
        SteelPathItem[] Rotation,
        SteelPathItem[] Evergreens,
        Incursions Incursions
    );
}