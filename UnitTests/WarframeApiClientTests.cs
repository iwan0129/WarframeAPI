using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using WarframeAPI;
using WarframeAPI.GameData;
using Xunit;

namespace UnitTests
{
    public class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _handlerFunc;

        public MockHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handlerFunc)
        {
            _handlerFunc = handlerFunc;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return _handlerFunc(request);
        }
    }

    public class WarframeApiClientTests
    {
        [Fact]
        public async Task Read_ReturnsData_WhenResponseIsSuccessful()
        {
            // Arrange
            var expectedTime = new DateTime(2023, 10, 27, 10, 0, 0, DateTimeKind.Utc);
            var expectedWarframe = new Warframe { Time = expectedTime };
            var json = JsonSerializer.Serialize(expectedWarframe, WarframeApiClient.JsonOptions);

            var handler = new MockHttpMessageHandler(request =>
                Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(json)
                }));

            var client = new WarframeApiClient(new HttpClient(handler));

            // Act
            var result = await client.Read<Warframe>(endPoint: "test");

            // Assert
            Assert.Equal(expectedTime, result.Time);
        }

        [Fact]
        public async Task Read_ThrowsWarframeApiException_WhenResponseIsError()
        {
            // Arrange
            var handler = new MockHttpMessageHandler(request =>
                Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Content = new StringContent("Internal Server Error")
                }));

            var client = new WarframeApiClient(new HttpClient(handler));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<WarframeApiException>(() => client.Read<Warframe>(endPoint: "error"));
            Assert.Contains("Internal Server Error", exception.Message);
        }

        [Fact]
        public void Parse_ReturnsObject_WhenJsonIsValid()
        {
            // Arrange
            var expectedTime = new DateTime(2023, 10, 27, 10, 0, 0, DateTimeKind.Utc);
            var expected = new Warframe { Time = expectedTime };
            var json = JsonSerializer.Serialize(expected, WarframeApiClient.JsonOptions);
            var client = new WarframeApiClient();

            // Act
            var result = client.Parse<Warframe>(json);

            // Assert
            Assert.Equal(expectedTime, result.Time);
        }

        [Fact]
        public void Parse_ThrowsJsonException_WhenJsonIsInvalid()
        {
            // Arrange
            string invalidJson = "{ \"invalid\": \"json\" "; // Missing closing brace
            var client = new WarframeApiClient();

            // Act & Assert
            Assert.ThrowsAny<JsonException>(() => client.Parse<Warframe>(invalidJson));
        }
    }
}