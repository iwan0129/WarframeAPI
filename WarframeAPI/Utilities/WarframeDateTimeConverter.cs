using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WarframeAPI.Utilities
{
    public class WarframeDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Unexpected token: {reader.TokenType}");
            }

            string dateString = reader.GetString();
            if (string.IsNullOrEmpty(dateString))
            {
                return default;
            }

            if (DateTime.TryParse(dateString, null, DateTimeStyles.RoundtripKind, out DateTime dateTime))
            {
                return dateTime;
            }

            // Handle weird dates that are out of range for DateTime
            // If it's a valid ISO 8601 string but the year is out of range, return DateTime.MaxValue
            return DateTime.MaxValue;
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
        }
    }
}
