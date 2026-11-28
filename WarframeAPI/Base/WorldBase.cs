using System;

namespace WarframeAPI.Base
{
    public abstract record WorldBase(
        string Id,
        DateTime Activation,
        DateTime Expiry,
        string TimeLeft
    );
}