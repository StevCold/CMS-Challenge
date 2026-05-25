using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CmsSync.Core.Dtos;
using CmsSync.Core.Entities;

namespace CmsSync.Core.Interfaces
{
    /// <summary>
    /// made the repository abstraction for CmsEntity persistence.
    /// split into write and read concerns to allow optimized query paths.
    /// </summary>
    public interface IEntityRepository
    {
        // write operations
        Task UpsertAsync(CmsEntity entity, CancellationToken ct = default);
        Task DeleteAsync(string id, CancellationToken ct = default);
        Task SetApiDisabledAsync(string id, bool disabled, CancellationToken ct = default);

        // read operations
        Task<CmsEntity?> GetByIdAsync(string id, CancellationToken ct = default);
        Task<IReadOnlyList<EntityListItemDto>> ListAsync(bool isAdmin, CancellationToken ct = default);
    }
}
