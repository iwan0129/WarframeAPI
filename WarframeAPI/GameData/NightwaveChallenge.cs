using System;
using System.Text.Json.Serialization;

namespace WarframeAPI.GameData
{
    public record NightwaveChallenge(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        bool IsDaliy,
        bool IsElite,
        [property: JsonPropertyName("desc")] string Description,
        string Title,
        int Reputation
    );
}