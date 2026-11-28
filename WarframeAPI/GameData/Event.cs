using System;
using System.Collections.Generic;

namespace WarframeAPI.GameData
{
    public record Event(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        int? MaximumScore,
        int? CurrentScore,
        object SmallInterval,
        object LargeInterval,
        string Description,
        string Tooltip,
        string Node,
        string[] ConcurrentNodes,
        string ScoreLocTag,
        Reward[] Rewards,
        bool Expired,
        double? Health,
        InterimStep[] InterimSteps,
        object[] ProgressSteps,
        bool IsPersonal,
        bool IsCommunity,
        object[] RegionDrops,
        object[] ArchwingDrops,
        string AsString,
        object Metadata,
        object[] CompletionBonuses,
        string ScoreVar,
        DateTime AltExpiry,
        DateTime AltActivation,
        Dictionary<string, DateTime> NextAlt
    );
}