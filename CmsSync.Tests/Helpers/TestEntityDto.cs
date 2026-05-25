using System;
using System.Text.Json.Serialization;

namespace CmsSync.Tests.Helpers
{
    /// <summary>
    /// i made a strongly-typed DTO for deserializing API responses in the tests.
    /// </summary>
    public class TestEntityDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("version")]
        public long Version { get; set; }

        [JsonPropertyName("payload")]
        public string Payload { get; set; } = "{}";

        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("apiDisabled")]
        public bool ApiDisabled { get; set; }

        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
