using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CmsSync.Core.Enums;
using CmsSync.Infrastructure.Auth;
using CmsSync.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace CmsSync.Tests.IntegrationTests
{
    public class EventProcessingTests
    {
        private static HttpClient CreateCmsClient(CustomWebApplicationFactory factory)
        {
            var client = factory.CreateClient();
            client.SetCmsAuth(BasicAuthDefaults.CmsUsername, BasicAuthDefaults.CmsPassword);
            return client;
        }

        private static HttpClient CreateAdminClient(CustomWebApplicationFactory factory)
        {
            var client = factory.CreateClient();
            client.SetUserAuth(BasicAuthDefaults.AdminUserEmail, BasicAuthDefaults.AdminUserPassword);
            return client;
        }

        [Fact]
        public async Task Publish_CreatesEntity()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            var payload = new { title = "Hello World" };
            var response = await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "evt-1", payload, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });
            response.EnsureSuccessStatusCode();

            var list = await admin.GetFromJsonAsync<TestEntityDto[]>("/api/entities");
            list.Should().NotBeNull();
            list!.Should().ContainSingle(e => e.Id == "evt-1");
        }

        [Fact]
        public async Task PublishThenUpdate_IncrementsVersion()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "evt-2", payload = new { title = "V1" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "evt-2", payload = new { title = "V2" }, version = 2, timestamp = "2024-01-02T00:00:00Z" }
            });

            var entity = await admin.GetFromJsonAsync<TestEntityDto>("/api/entities/evt-2");
            entity.Should().NotBeNull();
            entity!.Version.Should().Be(2);
        }

        [Fact]
        public async Task Delete_RemovesEntity()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "evt-3", payload = new { title = "X" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "delete", id = "evt-3", timestamp = "2024-01-02T00:00:00Z" }
            });

            var response = await admin.GetAsync("/api/entities/evt-3");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Unpublish_KeepsDataButMarksUnpublished()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "evt-4", payload = new { title = "Published" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "unPublish", id = "evt-4", payload = new { title = "Published" }, version = 1, timestamp = "2024-01-02T00:00:00Z" }
            });

            var entity = await admin.GetFromJsonAsync<TestEntityDto>("/api/entities/evt-4");
            entity.Should().NotBeNull();
            entity!.Status.Should().Be((int)EntityStatus.Unpublished);
        }

        [Fact]
        public async Task UnpublishAfterUpdateWithNoPriorPublish_KeepsLatestVersion()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "unPublish", id = "evt-5", payload = new { title = "V2-Unpublished" }, version = 2, timestamp = "2024-01-01T00:00:00Z" }
            });

            var entity = await admin.GetFromJsonAsync<TestEntityDto>("/api/entities/evt-5");
            entity.Should().NotBeNull();
            entity!.Version.Should().Be(2);
            entity.Status.Should().Be((int)EntityStatus.Unpublished);
            entity.Payload.Should().Contain("V2-Unpublished");
        }
    }
}
