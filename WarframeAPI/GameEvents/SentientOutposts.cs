using System;
using WarframeAPI.GameData;

namespace WarframeAPI.GameEvents
{
    public record SentientOutposts(
        Mission Mission,
        DateTime Activation,
        DateTime Expiry,
        bool Active,
        string Id
    );
}