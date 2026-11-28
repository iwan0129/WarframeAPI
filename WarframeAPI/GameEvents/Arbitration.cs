using System;

namespace WarframeAPI.GameEvents
{
    public record Arbitration(
        DateTime Activation,
        DateTime Expiry,
        string Enemy,
        string Type,
        bool Archwing,
        bool Sharkwing,
        string Node
    );
}