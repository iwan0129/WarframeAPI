using System;
using System.Threading.Tasks;

namespace WarframeAPI
{
    public interface IWarframeAPI
    {
        TimeSpan ReadTimeout { get; set; }
        T Parse<T>(string json);
        T Parse<T>(System.Text.Json.JsonDocument jsonDocument);
        Task<T> Read<T>(GamePlatform gamePlatform = GamePlatform.Pc, string endPoint = "");
    }
}
