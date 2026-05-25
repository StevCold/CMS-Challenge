using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CmsSync.Core.Dtos;
using CmsSync.Core.Entities;
using CmsSync.Core.Enums;
using CmsSync.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace CmsSync.Infrastructure.Services
{
    /// <summary>
    /// processes events sequentially within a batch to preserve ordering guarantees.
    /// </summary>
    public class EventProcessor : IEventProcessor
    {
        private readonly IEntityRepository _repository;
        private readonly ILogger<EventProcessor> _logger;

        public EventProcessor(IEntityRepository repository, ILogger<EventProcessor> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task ProcessBatchAsync(IEnumerable<CmsEventDto> events, CancellationToken ct = default)
        {
            // materialize to preserve order and allow multiple enums.
            var eventList = events.ToList();
            _logger.LogInformation("Processing batch of {Count} events", eventList.Count);

            foreach (var evt in eventList)
            {
                try
                {
                    await ProcessSingleAsync(evt, ct);
                }
                catch (Exception ex)
                {
                    // log and continue so that one bad event does not poison the entire batch.
                    _logger.LogError(ex, "Failed to process event Type={EventType} Id={EntityId}", evt.Type, evt.Id);
                }
            }

            _logger.LogInformation("Finished processing batch");
        }

        private async Task ProcessSingleAsync(CmsEventDto evt, CancellationToken ct)
        {
            switch (evt.Type)
            {
                case "publish":
                    await HandlePublishAsync(evt, ct);
                    break;
                case "delete":
                    await HandleDeleteAsync(evt, ct);
                    break;
                case "unPublish":
                    await HandleUnpublishAsync(evt, ct);
                    break;
                default:
                    _logger.LogWarning("Unknown event type {EventType} for entity {EntityId}", evt.Type, evt.Id);
                    break;
            }
        }

        private async Task HandlePublishAsync(CmsEventDto evt, CancellationToken ct)
        {
            if (evt.Version == null)
            {
                _logger.LogWarning("Publish event for {EntityId} missing version. Skipping.", evt.Id);
                return;
            }

            var payload = SerializePayload(evt.Payload);
            var entity = new CmsEntity
            {
                Id = evt.Id,
                Version = evt.Version.Value,
                Payload = payload,
                Status = EntityStatus.Published,
                UpdatedAt = evt.Timestamp.UtcDateTime
            };

            await _repository.UpsertAsync(entity, ct);
            _logger.LogInformation("Published entity {EntityId} version {Version}", evt.Id, evt.Version.Value);
        }

        private async Task HandleDeleteAsync(CmsEventDto evt, CancellationToken ct)
        {
            await _repository.DeleteAsync(evt.Id, ct);
            _logger.LogInformation("Deleted entity {EntityId}", evt.Id);
        }

        private async Task HandleUnpublishAsync(CmsEventDto evt, CancellationToken ct)
        {
            if (evt.Version == null)
            {
                _logger.LogWarning("Unpublish event for {EntityId} missing version. Skipping.", evt.Id);
                return;
            }

            var payload = SerializePayload(evt.Payload);
            var entity = new CmsEntity
            {
                Id = evt.Id,
                Version = evt.Version.Value,
                Payload = payload,
                Status = EntityStatus.Unpublished,
                UpdatedAt = evt.Timestamp.UtcDateTime
            };

            await _repository.UpsertAsync(entity, ct);
            _logger.LogInformation("Unpublished entity {EntityId} version {Version}", evt.Id, evt.Version.Value);
        }

        private static string SerializePayload(object? payload)
        {
            if (payload == null)
            {
                return "{}";
            }

            // if already a JsonElement, arrange it compactly.
            if (payload is JsonElement element)
            {
                return element.ToString() ?? "{}";
            }

            return JsonSerializer.Serialize(payload);
        }
    }
}
