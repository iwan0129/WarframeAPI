using System;
using System.Threading.Tasks;
using WarframeAPI;
using WarframeAPI.GameData;
using Xunit;

namespace UnitTests
{
    public class ApiIntegrationTests
    {
        [Fact]
        public async Task Api_Read_ReturnsData()
        {
            // Act
            var warframe = await API.Read<Warframe>();

            // Assert
            Assert.True(warframe != default);
        }

        [Fact]
        public async Task Api_ReadWithEndpoint_ReturnsData()
        {
            // Act
            var nightWave = await API.Read<Nightwave>(endPoint: "nightwave");

            // Assert
            Assert.True(nightWave != default);
        }

        [Fact]
        public async Task Api_ReadArray_ReturnsArray()
        {
            // Act
            var news = await API.Read<News[]>();

            // Assert
            Assert.True(news != null);
        }
    }
}