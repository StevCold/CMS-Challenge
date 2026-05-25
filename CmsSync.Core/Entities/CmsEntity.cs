using System;
using CmsSync.Core.Enums;

namespace CmsSync.Core.Entities
{
    /// <summary>
    /// domain entity representing a CMS item synchronized into the local store.
    /// it keeps track of versioning, publish state, and an optional local API disable flag.
    /// </summary>
    public class CmsEntity
    {
        /// <summary>
        /// the CMS-assigned unique identifier made it a string not an auto-incr int
        /// </summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// the latest known version from the CMS.
        /// </summary>
        public long Version { get; set; }

        /// <summary>
        /// raw JSON payload. I store it as a string to remain indifferent of CMS schema changes.
        /// </summary>
        public string Payload { get; set; } = "{}";

        /// <summary>
        /// current sync status: Published or Unpublished.
        /// </summary>
        public EntityStatus Status { get; set; }

        /// <summary>
        /// local override set by an admin through the REST API.
        /// when true, the entity should be hidden from regular users regardless of CMS status.
        /// this does NOT go back to the CMS.
        /// </summary>
        public bool ApiDisabled { get; set; }

        /// <summary>
        /// I stored as DateTime because SQLite does not support DateTimeOffset in ORDER BY.
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }
}
