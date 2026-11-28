namespace WarframeAPI.GameEvents
{
    public record ConstructionProgress(
        string Id,
        string FomorianProgress,
        string RazorbackProgress,
        string UnknownProgress
    );
}
