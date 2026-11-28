using System;
using System.Text.Json.Serialization;

namespace WarframeAPI.GameData
{
    public record GlobalUpgrade(
        DateTime Start,
        DateTime End,
        string Upgrade,
        string Operation,
        string OperationSymbol,
        int UpgradeOperationValue,
        bool Expired,
        string ETA,
        [property: JsonPropertyName("desc")] string Description
    );
}