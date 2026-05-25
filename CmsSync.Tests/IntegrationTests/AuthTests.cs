using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CmsSync.Infrastructure.Auth;
using CmsSync.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace CmsSync.Tests.IntegrationTests
{
    public class AuthTests
    {
        [Fact]
        public async Task CmsEvents_WithoutAuth_Returns401()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.ClearAuth();

            var response = await client.PostAsJsonAsync("/cms/events", new[] { new { type = "publish", id = "a", version = 1, timestamp = "2024-01-01T00:00:00Z" } });

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task CmsEvents_WithInvalidCredentials_Returns401()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.SetCmsAuth(BasicAuthDefaults.CmsUsername, "wrong-password");

            var response = await client.PostAsJsonAsync("/cms/events", new[] { new { type = "publish", id = "a", version = 1, timestamp = "2024-01-01T00:00:00Z" } });

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task CmsEvents_WithValidCredentials_Returns200()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.SetCmsAuth(BasicAuthDefaults.CmsUsername, BasicAuthDefaults.CmsPassword);

            var response = await client.PostAsJsonAsync("/cms/events", new[] { new { type = "publish", id = "a", version = 1, timestamp = "2024-01-01T00:00:00Z" } });

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ApiEntities_WithoutAuth_Returns401()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.ClearAuth();

            var response = await client.GetAsync("/api/entities");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ApiEntities_WithInvalidUser_Returns401()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.SetUserAuth("nobody@example.com", "badpass");

            var response = await client.GetAsync("/api/entities");

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task ApiEntities_WithValidRegularUser_Returns200()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.SetUserAuth(BasicAuthDefaults.RegularUserEmail, BasicAuthDefaults.RegularUserPassword);

            var response = await client.GetAsync("/api/entities");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ApiEntities_WithValidAdmin_Returns200()
        {
            using var factory = new CustomWebApplicationFactory();
            var client = factory.CreateClient();
            client.SetUserAuth(BasicAuthDefaults.AdminUserEmail, BasicAuthDefaults.AdminUserPassword);

            var response = await client.GetAsync("/api/entities");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
