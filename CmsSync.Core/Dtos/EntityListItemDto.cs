using System;
using CmsSync.Core.Enums;

namespace CmsSync.Core.Dtos
{
    /// <summary>
    /// the read-model DTO returned by the REST API when listing entities.
    /// </summary>
    public class EntityListItemDto
    {
        public string Id { get; set; } = string.Empty;
        public long Version { get; set; }
        public string Payload { get; set; } = "{}";
        public EntityStatus Status { get; set; }
        public bool ApiDisabled { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
