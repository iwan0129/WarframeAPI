using System;

namespace WarframeAPI.GameData
{
    public record ConclaveChallenge(
        string Id,
        DateTime Expiry,
        DateTime Activation,
        int Amount,
        string Mode,
        string Category,
        string ETA,
        bool Expired,
        bool Daily,
        bool RootChallenge,
        string EndString,
        string Description,
        string Title,
        int Standing,
        string AsString
    );
}