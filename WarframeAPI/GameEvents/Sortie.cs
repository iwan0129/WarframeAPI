using System;
using System.Text.Json.Serialization;
using WarframeAPI.GameData;

namespace WarframeAPI.GameEvents
{
    public record Sortie(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        string RewardPool,
        [property: JsonPropertyName("variants")] MissionVariant[] MissionVariants,
        string Boss,
        string Faction,
        bool Expired,
        string ETA
    );
}