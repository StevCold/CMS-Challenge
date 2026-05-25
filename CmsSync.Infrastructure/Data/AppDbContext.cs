using Microsoft.EntityFrameworkCore;

namespace CmsSync.Infrastructure.Data
{
    /// <summary>
    /// change tracking is enabled (default) so that SaveChangesAsync works normally.
    /// </summary>
    public class AppDbContext : AppDbContextBase
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
