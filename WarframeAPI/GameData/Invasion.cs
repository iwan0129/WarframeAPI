using System;
using System.Text.Json.Serialization;

namespace WarframeAPI.GameData
{
    public record Invasion(
        string Id,
        DateTime Activation,
        string StartString,
        string Node,
        string NodeKey,
        [property: JsonPropertyName("desc")] string Description,
        InvasionFaction Attacker,
        InvasionFaction Defender,
        bool VsInfestation,
        int Count,
        int RequiredRuns,
        double Completion,
        bool Completed,
        string ETA,
        string[] RewardTypes
    );
}