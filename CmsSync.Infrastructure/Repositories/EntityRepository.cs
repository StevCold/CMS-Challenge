using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CmsSync.Core.Dtos;
using CmsSync.Core.Entities;
using CmsSync.Core.Enums;
using CmsSync.Core.Interfaces;
using CmsSync.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CmsSync.Infrastructure.Repositories
{
    /// <summary>
    /// EF Core implementation of IEntityRepository.
    /// I used the write context for mutations and the read-only context for queries.
    /// </summary>
    public class EntityRepository : IEntityRepository
    {
        private readonly AppDbContext _writeContext;
        private readonly ReadOnlyAppDbContext _readContext;
        private readonly ILogger<EntityRepository> _logger;

        public EntityRepository(AppDbContext writeContext, ReadOnlyAppDbContext readContext, ILogger<EntityRepository> logger)
        {
            _writeContext = writeContext;
            _readContext = readContext;
            _logger = logger;
        }

        public async Task UpsertAsync(CmsEntity entity, CancellationToken ct = default)
        {
            var existing = await _writeContext.Entities.FindAsync(new object?[] { entity.Id }, cancellationToken: ct);
            if (existing == null)
            {
                _writeContext.Entities.Add(entity);
                _logger.LogInformation("Inserting new entity {EntityId} with version {Version} and status {Status}", entity.Id, entity.Version, entity.Status);
            }
            else
            {
                // overwrite with latest CMS data.
                existing.Version = entity.Version;
                existing.Payload = entity.Payload;
                existing.Status = entity.Status;
                existing.UpdatedAt = entity.UpdatedAt;
                // I intentionally do NOT touch ApiDisabled here because that is a local override.
                _logger.LogInformation("Updating entity {EntityId} to version {Version} with status {Status}", entity.Id, entity.Version, entity.Status);
            }

            await _writeContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(string id, CancellationToken ct = default)
        {
            var existing = await _writeContext.Entities.FindAsync(new object?[] { id }, cancellationToken: ct);
            if (existing != null)
            {
                _writeContext.Entities.Remove(existing);
                await _writeContext.SaveChangesAsync(ct);
                _logger.LogInformation("Hard-deleted entity {EntityId}", id);
            }
            else
            {
                _logger.LogWarning("Delete requested for non-existent entity {EntityId}", id);
            }
        }

        public async Task SetApiDisabledAsync(string id, bool disabled, CancellationToken ct = default)
        {
            var existing = await _writeContext.Entities.FindAsync(new object?[] { id }, cancellationToken: ct);
            if (existing == null)
            {
                throw new InvalidOperationException($"Entity {id} not found.");
            }

            existing.ApiDisabled = disabled;
            await _writeContext.SaveChangesAsync(ct);
            _logger.LogInformation("Set ApiDisabled={Disabled} for entity {EntityId} locally", disabled, id);
        }

        public Task<CmsEntity?> GetByIdAsync(string id, CancellationToken ct = default)
        {
            return _readContext.Entities
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, ct);
        }

        public async Task<IReadOnlyList<EntityListItemDto>> ListAsync(bool isAdmin, CancellationToken ct = default)
        {
            var query = _readContext.Entities.AsNoTracking().AsQueryable();

            if (!isAdmin)
            {
                // regular users see only published entities that are not locally disabled.
                query = query.Where(e => e.Status == EntityStatus.Published && !e.ApiDisabled);
            }
            // admins see everything; no additional filter applied.

            var result = await query
                .OrderByDescending(e => e.UpdatedAt)
                .Select(e => new EntityListItemDto
                {
                    Id = e.Id,
                    Version = e.Version,
                    Payload = e.Payload,
                    Status = e.Status,
                    ApiDisabled = e.ApiDisabled,
                    UpdatedAt = e.UpdatedAt
                })
                .ToListAsync(ct);

            return result;
        }
    }
}
