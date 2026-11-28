namespace WarframeAPI.GameData
{
    public record SyndicateJob(
        string Id,
        string[] RewardPool,
        string Type,
        int[] EnemyLevels,
        int[] StandingStages,
        int MinMR
    );
}