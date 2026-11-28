namespace WarframeAPI.GameData
{
    public record InvasionReward(
        string[] Items,
        CountedItem[] CountedItems,
        int Credits,
        string AsString,
        string ItemString,
        string Thumbnail,
        int Color
    );
}
