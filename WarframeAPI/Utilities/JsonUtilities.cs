using System;
using System.Text.Json;

namespace WarframeAPI.Utilities
{
    public static class JsonUtilities
    {
        public static JsonElement? GetPropertyJson(this JsonDocument jsonDocument, string propertyName)
        {
            if (jsonDocument.RootElement.TryGetProperty(propertyName, out JsonElement element))
            {
                return element;
            }

            foreach (var property in jsonDocument.RootElement.EnumerateObject())
            {
                if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    return property.Value;
                }
            }

            return null;
        }
    }
}