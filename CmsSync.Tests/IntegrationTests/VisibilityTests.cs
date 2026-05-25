using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CmsSync.Infrastructure.Auth;
using CmsSync.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace CmsSync.Tests.IntegrationTests
{
    public class VisibilityTests
    {
        private static HttpClient CreateCmsClient(CustomWebApplicationFactory factory)
        {
            var client = factory.CreateClient();
            client.SetCmsAuth(BasicAuthDefaults.CmsUsername, BasicAuthDefaults.CmsPassword);
            return client;
        }

        private static HttpClient CreateRegularClient(CustomWebApplicationFactory factory)
        {
            var client = factory.CreateClient();
            client.SetUserAuth(BasicAuthDefaults.RegularUserEmail, BasicAuthDefaults.RegularUserPassword);
            return client;
        }

        private static HttpClient CreateAdminClient(CustomWebApplicationFactory factory)
        {
            var client = factory.CreateClient();
            client.SetUserAuth(BasicAuthDefaults.AdminUserEmail, BasicAuthDefaults.AdminUserPassword);
            return client;
        }

        [Fact]
        public async Task RegularUser_CannotSeeUnpublishedEntities()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var regular = CreateRegularClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "unPublish", id = "vis-1", payload = new { title = "Hidden" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            var list = await regular.GetFromJsonAsync<TestEntityDto[]>("/api/entities");
            list.Should().NotBeNull();
            list!.Should().BeEmpty();
        }

        [Fact]
        public async Task Admin_CanSeeUnpublishedEntities()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "unPublish", id = "vis-2", payload = new { title = "Hidden" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            var list = await admin.GetFromJsonAsync<TestEntityDto[]>("/api/entities");
            list.Should().NotBeNull();
            list!.Should().ContainSingle(e => e.Id == "vis-2");
        }

        [Fact]
        public async Task RegularUser_CannotSeeApiDisabledEntities()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);
            var regular = CreateRegularClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "vis-3", payload = new { title = "Live" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            await admin.PostAsync("/api/entities/vis-3/disable", null);

            var list = await regular.GetFromJsonAsync<TestEntityDto[]>("/api/entities");
            list.Should().NotBeNull();
            list!.Should().BeEmpty();
        }

        [Fact]
        public async Task Admin_CanSeeApiDisabledEntities()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "publish", id = "vis-4", payload = new { title = "Live" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            await admin.PostAsync("/api/entities/vis-4/disable", null);

            var list = await admin.GetFromJsonAsync<TestEntityDto[]>("/api/entities");
            list.Should().NotBeNull();
            list!.Should().ContainSingle(e => e.Id == "vis-4" && e.ApiDisabled);
        }

        [Fact]
        public async Task RegularUser_GetById_Unpublished_Returns404()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var regular = CreateRegularClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "unPublish", id = "vis-5", payload = new { title = "Hidden" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            var response = await regular.GetAsync("/api/entities/vis-5");
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Admin_GetById_Unpublished_Returns200()
        {
            using var factory = new CustomWebApplicationFactory();
            var cms = CreateCmsClient(factory);
            var admin = CreateAdminClient(factory);

            await cms.PostAsJsonAsync("/cms/events", new[]
            {
                new { type = "unPublish", id = "vis-6", payload = new { title = "Hidden" }, version = 1, timestamp = "2024-01-01T00:00:00Z" }
            });

            var response = await admin.GetAsync("/api/entities/vis-6");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
