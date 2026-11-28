using System;
using WarframeAPI.GameData;

namespace WarframeAPI.GameData
{
    public record SyndicateMission(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        string Syndicate,
        string[] Nodes,
        SyndicateJob[] Jobs
    );
}