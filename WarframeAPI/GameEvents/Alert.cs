using System;
using WarframeAPI.GameData;

namespace WarframeAPI.GameEvents
{
    public record Alert(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        AlertMission Mission,
        string ETA,
        string[] RewardTypes
    );
}