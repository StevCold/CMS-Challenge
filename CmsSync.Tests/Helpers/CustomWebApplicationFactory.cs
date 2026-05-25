using System;
using System.Data.Common;
using CmsSync.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CmsSync.Tests.Helpers
{
    /// <summary>
    /// this is a custom WebApplicationFactory that swaps the real SQLite database
    /// with an isolated in-memory database for integration tests.
    /// it uses a shared SQLite connection so both write and read contexts
    /// see the same in memory store.
    /// </summary>
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection _connection;

        public CustomWebApplicationFactory()
        {
            // open a shared in memory connection that lives for the lifetime of the factory.
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // remove the real DbContext registrations.
                var descriptorWrite = services.BuildServiceProvider()
                    .GetService<DbContextOptions<AppDbContext>>();
                // I can`t easily remove by type, so I made replace by removing all DbContextOptions.
                // I think a clean way is to remove the descriptors for the specific types
                // but for this now, I will re-register and override.

                // remove existing registrations to avoid conflicts.
                var descriptorsToRemove = new[]
                {
                    typeof(DbContextOptions<AppDbContext>),
                    typeof(DbContextOptions<ReadOnlyAppDbContext>)
                };

                foreach (var t in descriptorsToRemove)
                {
                    var desc = services.FirstOrDefault(d => d.ServiceType == t);
                    if (desc != null)
                    {
                        services.Remove(desc);
                    }
                }

                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlite(_connection));

                services.AddDbContext<ReadOnlyAppDbContext>(options =>
                    options.UseSqlite(_connection));

                // I must ensure that the schema is created.
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var writeDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                writeDb.Database.EnsureCreated();
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _connection.Close();
            _connection.Dispose();
        }
    }
}
