using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CmsSync.Core.Dtos;

namespace CmsSync.Core.Interfaces
{
    /// <summary>
    /// it processes a batch of CMS events stably and in-order.
    /// </summary>
    public interface IEventProcessor
    {
        Task ProcessBatchAsync(IEnumerable<CmsEventDto> events, CancellationToken ct = default);
    }
}
