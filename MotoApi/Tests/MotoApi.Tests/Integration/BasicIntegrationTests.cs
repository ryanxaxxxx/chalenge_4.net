using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MotoApi.Tests.Integration
{
    public class BasicIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public BasicIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task HealthEndpoint_Should_Return_200()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/health");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task VersionedEndpoint_Should_Require_ApiKey()
        {
            var client = _factory.CreateClient();
            var unauthorized = await client.GetAsync("/api/v1/moto");
            Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        }

        [Fact]
        public async Task VersionedEndpoint_With_ApiKey_Should_Proceed_UnauthorizedIfControllerAuth()
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("X-Api-Key", "dev-secret-key-change-me");
            var response = await client.GetAsync("/api/v1/moto");
            
            Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}


