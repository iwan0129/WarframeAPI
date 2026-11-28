using System;
using System.Text.Json;
using WarframeAPI.Utilities;
using Xunit;

namespace UnitTests
{
    public class WarframeDateTimeConverterTests
    {
        [Fact]
        public void Read_ValidIsoDate_ReturnsDateTime()
        {
            // Arrange
            var json = "\"2023-10-27T10:00:00Z\"";
            var options = new JsonSerializerOptions();
            options.Converters.Add(new WarframeDateTimeConverter());

            // Act
            var result = JsonSerializer.Deserialize<DateTime>(json, options);

            // Assert
            Assert.Equal(new DateTime(2023, 10, 27, 10, 0, 0, DateTimeKind.Utc), result);
        }

        [Fact]
        public void Read_ExtremeDate_ReturnsDateTimeMaxValue()
        {
            // Arrange
            // A date that is way out of range for DateTime, e.g., year 999999
            var json = "\"999999-01-01T00:00:00Z\"";
            var options = new JsonSerializerOptions();
            options.Converters.Add(new WarframeDateTimeConverter());

            // Act
            var result = JsonSerializer.Deserialize<DateTime>(json, options);

            // Assert
            Assert.Equal(DateTime.MaxValue, result);
        }

        [Fact]
        public void Read_EmptyString_ReturnsDefault()
        {
            // Arrange
            var json = "\"\"";
            var options = new JsonSerializerOptions();
            options.Converters.Add(new WarframeDateTimeConverter());

            // Act
            var result = JsonSerializer.Deserialize<DateTime>(json, options);

            // Assert
            Assert.Equal(default, result);
        }

        [Fact]
        public void Write_ValidDateTime_WritesIsoString()
        {
            // Arrange
            var date = new DateTime(2023, 10, 27, 10, 0, 0, DateTimeKind.Utc);
            var options = new JsonSerializerOptions();
            options.Converters.Add(new WarframeDateTimeConverter());

            // Act
            var json = JsonSerializer.Serialize(date, options);

            // Assert
            Assert.Equal("\"2023-10-27T10:00:00.000Z\"", json);
        }
    }
}