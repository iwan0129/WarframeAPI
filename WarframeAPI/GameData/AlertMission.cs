namespace WarframeAPI.GameData
{
    public record AlertMission(
        string Description,
        string Node,
        string Type,
        string Faction,
        Reward Reward,
        int MinEnemyLevel,
        int MaxEnemyLevel,
        int MaxWaveNum,
        bool Nightmare,
        bool ArchwingRequired,
        bool IsSharkwing,
        string LevelOverride,
        string EnemySpec,
        string[] AdvancedSpawners,
        string[] RequiredItems,
        string[] LevelAuras
    );
}