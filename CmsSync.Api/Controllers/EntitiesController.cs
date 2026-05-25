using System.Threading;
using System.Threading.Tasks;
using CmsSync.Core.Interfaces;
using CmsSync.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace CmsSync.Api.Controllers
{
    /// <summary>
    /// the public REST API for consumers to list and locally disable entities.
    /// </summary>
    [ApiController]
    [Route("api/entities")]
    [Authorize(AuthenticationSchemes = BasicAuthDefaults.UserScheme)]
    public class EntitiesController : ControllerBase
    {
        private readonly IEntityRepository _repository;
        private readonly IUserContext _userContext;
        private readonly ILogger<EntitiesController> _logger;

        public EntitiesController(IEntityRepository repository, IUserContext userContext, ILogger<EntitiesController> logger)
        {
            _repository = repository;
            _userContext = userContext;
            _logger = logger;
        }

        /// <summary>
        /// it lists entities visible to the current user.
        /// the regular users see only published, non-disabled entities.
        /// the admins see everything including unpublished and locally disabled items.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> List(CancellationToken ct)
        {
            _logger.LogInformation("List requested by {Email} (Admin={IsAdmin})", _userContext.Email, _userContext.IsAdmin);
            var items = await _repository.ListAsync(_userContext.IsAdmin, ct);
            return Ok(items);
        }

        /// <summary>
        /// it retrieves a single entity by ID if visible to the caller.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id, CancellationToken ct)
        {
            var entity = await _repository.GetByIdAsync(id, ct);
            if (entity == null)
            {
                return NotFound(new { message = $"Entity {id} not found." });
            }

            // enforce visibility rules for basic users.
            if (!_userContext.IsAdmin)
            {
                if (entity.Status != Core.Enums.EntityStatus.Published || entity.ApiDisabled)
                {
                    return NotFound(new { message = $"Entity {id} not found." });
                }
            }

            return Ok(entity);
        }

        /// <summary>
        /// admin-only: locally disable an entity so it is hidden from basic users.
        /// </summary>
        [HttpPost("{id}/disable")]
        [Authorize(AuthenticationSchemes = BasicAuthDefaults.UserScheme, Roles = "Admin")]
        public async Task<IActionResult> Disable(string id, CancellationToken ct)
        {
            _logger.LogInformation("Admin {Email} disabling entity {EntityId} locally", _userContext.Email, id);
            await _repository.SetApiDisabledAsync(id, true, ct);
            return NoContent();
        }
    }
}
