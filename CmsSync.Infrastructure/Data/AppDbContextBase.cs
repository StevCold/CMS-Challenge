using CmsSync.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CmsSync.Infrastructure.Data
{
    /// <summary>
    /// base DbContext containing the shared model configuration.
    /// both writer and read-only contexts derive from this to guarantee identical schema.
    /// </summary>
    public abstract class AppDbContextBase : DbContext
    {
        protected AppDbContextBase(DbContextOptions options) : base(options)
        {
        }

        public DbSet<CmsEntity> Entities => Set<CmsEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<CmsEntity>();
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(128);
            entity.Property(e => e.Payload).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(e => e.UpdatedAt).IsRequired();
            entity.Property(e => e.Version).IsRequired();
            entity.Property(e => e.ApiDisabled).HasDefaultValue(false);

            // index for fast filtering by status and local disable flag.
            entity.HasIndex(e => new { e.Status, e.ApiDisabled });
        }
    }
}
