using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CmsSync.Core.Dtos;
using CmsSync.Core.Interfaces;
using CmsSync.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CmsSync.Api.Controllers
{
    /// <summary>
    /// endpoint receiving batch events from the CMS.
    /// I secured it via CMS-specific Basic Authentication.
    /// </summary>
    [ApiController]
    [Route("cms/events")]
    [Authorize(AuthenticationSchemes = BasicAuthDefaults.CmsScheme)]
    public class CmsEventsController : ControllerBase
    {
        private readonly IEventProcessor _processor;
        private readonly ILogger<CmsEventsController> _logger;

        public CmsEventsController(IEventProcessor processor, ILogger<CmsEventsController> logger)
        {
            _processor = processor;
            _logger = logger;
        }

        /// <summary>
        /// it accepts a batch of CMS events and processes them sequentially.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ReceiveEvents(
            [FromBody] List<CmsEventDto> events,
            CancellationToken ct)
        {
            if (events == null || events.Count == 0)
            {
                _logger.LogWarning("Received empty event batch");
                return BadRequest(new { message = "Event batch cannot be empty." });
            }

            _logger.LogInformation("Received batch of {Count} events from CMS", events.Count);

            await _processor.ProcessBatchAsync(events, ct);

            return Ok(new { processed = events.Count });
        }
    }
}
