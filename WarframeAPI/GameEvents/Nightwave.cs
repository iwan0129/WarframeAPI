using System;
using WarframeAPI.GameData;

namespace WarframeAPI.GameEvents
{
    public record Nightwave(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        int Season,
        string Tag,
        int Phase,
        object Params,
        NightwaveChallenge[] PossibleChallenges,
        NightwaveChallenge[] ActiveChallenges,
        string[] RewardTypes
    );
}