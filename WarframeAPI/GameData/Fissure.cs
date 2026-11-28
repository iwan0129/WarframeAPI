using System;

namespace WarframeAPI.GameData
{
    public record Fissure(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        string Node,
        string NodeKey,
        string MissionType,
        string MissionKey,
        string Enemy,
        string EnemyKey,
        string Tier,
        int TierNum,
        bool Expired,
        string ETA,
        bool IsStorm
    );
}