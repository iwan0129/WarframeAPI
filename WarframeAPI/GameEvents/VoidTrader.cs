using System;
using WarframeAPI.GameData;

namespace WarframeAPI.GameEvents
{
    public record VoidTrader(
        string Id,
        DateTime Activation,
        string StartString,
        DateTime Expiry,
        bool Active,
        string Character,
        string Location,
        VoidTraderItem[] Inventory,
        string PsId,
        string EndString
    );
}