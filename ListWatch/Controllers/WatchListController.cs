using ListWatch.DTOs;
using ListWatch.Results;
using ListWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ListWatch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WatchListController : ControllerBase
    {
        private readonly IWatchListService _service;

        public WatchListController(IWatchListService service)
        {
            _service = service;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedAccessException("User ID claim not found in token.");
            return userId;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResult<WatchListItemDto>>> GetAllForCurrentUserAsync(
            [FromQuery] string? status,
            [FromQuery] string? type,
            [FromQuery] string? genre,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var userId = GetCurrentUserId();
            var paginatedResult = await _service.GetAllByUserIdAsync(userId, status, type, genre, pageNumber, pageSize);
            return Ok(paginatedResult);
        }

        // --- FIX: ADD A "Name" TO THE [HttpGet] ATTRIBUTE ---
        [HttpGet("{id}", Name = "GetWatchListItemById")]
        public async Task<ActionResult<WatchListItemDto>> GetByIdAsync(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<WatchListItemDto>> CreateAsync(CreateWatchListItemDto dto)
        {
            var userId = GetCurrentUserId();
            var result = await _service.CreateAsync(dto, userId);

            if (!result.Succeeded)
                return HandleServiceResult(result);

            // --- FIX: CHANGE FROM CreatedAtAction TO CreatedAtRoute ---
            return CreatedAtRoute("GetWatchListItemById", new { id = result.Data!.Id }, result.Data);
        }

        // (The rest of the file remains the same)
        [HttpPatch("{id}/toggleFavorite")] // A PATCH request is semantically correct for a partial update.
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _service.ToggleFavoriteAsync(id, userId);

            // For a successful toggle, a 204 No Content is the best response
            // as we don't need to send the whole object back.
            return result.Succeeded ? NoContent() : HandleServiceResult(result);
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, UpdateWatchListItemDto dto)
        {
            var userId = GetCurrentUserId();
            var result = await _service.UpdateAsync(id, dto, userId);
            return result.Succeeded ? NoContent() : HandleServiceResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var userId = GetCurrentUserId();
            var result = await _service.DeleteAsync(id, userId);
            return result.Succeeded ? NoContent() : HandleServiceResult(result);
        }

        private ActionResult HandleServiceResult(ServiceResult result)
        {
            return result.ResultType switch
            {
                ServiceResultType.NotFound => NotFound(result.ErrorMessage),
                ServiceResultType.Conflict => Conflict(result.ErrorMessage),
                _ => BadRequest(result.ErrorMessage)
            };
        }
    }
}