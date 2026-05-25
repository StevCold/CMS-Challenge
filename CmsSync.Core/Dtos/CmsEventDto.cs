using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CmsSync.Core.Dtos
{
    /// <summary>
    /// the ingestion DTO representing a single event coming from the CMS pipeline.
    /// </summary>
    public class CmsEventDto
    {
        /// <summary>
        /// event type: publish, delete, or unPublish.
        /// </summary>
        [Required]
        [JsonPropertyName("type")]
        [RegularExpression("^(publish|delete|unPublish)$", ErrorMessage = "Type must be 'publish', 'delete', or 'unPublish'.")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// CMS entity identifier.
        /// </summary>
        [Required]
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// optional payload. Required for publish and unPublish; must be null/ignored for delete.
        /// </summary>
        [JsonPropertyName("payload")]
        public object? Payload { get; set; }

        /// <summary>
        /// entity version. Required for publish and unPublish.
        /// </summary>
        [JsonPropertyName("version")]
        public long? Version { get; set; }

        /// <summary>
        /// timestamp in UTC.
        /// </summary>
        [Required]
        [JsonPropertyName("timestamp")]
        public DateTimeOffset Timestamp { get; set; }
    }
}
