namespace WarframeAPI.GameData
{
    public record Reward(
        string[] Items,
        CountedItem[] CountedItems,
        int Credits,
        string AsString,
        string ItemString,
        string Thumbnail,
        int Color
    );
}
