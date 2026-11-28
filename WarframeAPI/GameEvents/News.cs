using System;
using System.Collections.Generic;

namespace WarframeAPI.GameEvents
{
    public record News(
        string Id,
        string Message,
        string Link,
        string ImageLink,
        bool Priority,
        DateTime Date,
        string ETA,
        bool Update,
        bool PrimeAccess,
        bool Stream,
        Dictionary<string, string> Translations,
        string AsString
    );
}