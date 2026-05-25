using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CmsSync.Infrastructure.Data
{
    /// <summary>
    /// disables change tracking and blocks all write operations to enforce the read-only contract for runtime.
    /// </summary>
    public class ReadOnlyAppDbContext : AppDbContextBase
    {
        public ReadOnlyAppDbContext(DbContextOptions<ReadOnlyAppDbContext> options) : base(options)
        {
            // no-tracking by default for all queries issued through this context.
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        public override int SaveChanges()
        {
            throw new InvalidOperationException("This context is read-only. Use AppDbContext for write operations.");
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            throw new InvalidOperationException("This context is read-only. Use AppDbContext for write operations.");
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("This context is read-only. Use AppDbContext for write operations.");
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("This context is read-only. Use AppDbContext for write operations.");
        }
    }
}
