using ListWatch.DTOs;
using ListWatch.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ListWatch.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedAccessException("User ID claim not found in token.");
            return userId;
        }

        [HttpGet("summary")]
        public async Task<ActionResult<DashboardDto>> GetSummary()
        {
            var userId = GetCurrentUserId();
            var result = await _dashboardService.GetSummaryAsync(userId);
            return Ok(result);
        }
    }
}