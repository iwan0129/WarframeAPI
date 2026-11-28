using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WarframeAPI.Utilities;

namespace WarframeAPI
{
    public class WarframeApiClient : IWarframeAPI
    {
        private readonly HttpClient _httpClient;

        public WarframeApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public WarframeApiClient() : this(new HttpClient { Timeout = TimeSpan.FromMinutes(1) })
        {
        }

        public const string Url = "https://api.warframestat.us";

        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new WarframeDateTimeConverter() }
        };

        public TimeSpan ReadTimeout
        {
            get => _httpClient.Timeout;
            set => _httpClient.Timeout = value;
        }

        public T Parse<T>(string json)
        {
            using JsonDocument jsonDocument = JsonDocument.Parse(json);
            return ParseInternal<T>(jsonDocument);
        }

        public T Parse<T>(JsonDocument jsonDocument)
        {
            return ParseInternal<T>(jsonDocument);
        }

        private T ParseInternal<T>(JsonDocument jsonDocument)
        {
            Type type = typeof(T);

            JsonElement element = jsonDocument.RootElement.ValueKind switch
            {
                JsonValueKind.Array => jsonDocument.RootElement,
                _ => jsonDocument.GetPropertyJson(type.GetElementType()?.Name ?? type.Name) ?? jsonDocument.RootElement
            };

            return JsonSerializer.Deserialize<T>(element.GetRawText(), JsonOptions);
        }

        public async Task<T> Read<T>(GamePlatform gamePlatform = GamePlatform.Pc, string endPoint = "")
        {
            using HttpResponseMessage response = await _httpClient.GetAsync($"{Url}/{gamePlatform}/{endPoint}");
            string responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new WarframeApiException(responseContent);
            }

            return Parse<T>(responseContent);
        }
    }
}
