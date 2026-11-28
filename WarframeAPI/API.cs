using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace WarframeAPI
{
    public static class API
    {
        private static readonly IWarframeAPI _client = new WarframeApiClient();

        public const string Url = WarframeApiClient.Url;

        public static readonly JsonSerializerOptions JsonOptions = WarframeApiClient.JsonOptions;

        public static TimeSpan ReadTimeout
        {
            get => _client.ReadTimeout;
            set => _client.ReadTimeout = value;
        }

        public static T Parse<T>(string json) => _client.Parse<T>(json);

        public static T Parse<T>(JsonDocument jsonDocument) => _client.Parse<T>(jsonDocument);

        public static Task<T> Read<T>(GamePlatform gamePlatform = GamePlatform.Pc, string endPoint = "")
            => _client.Read<T>(gamePlatform, endPoint);
    }
}