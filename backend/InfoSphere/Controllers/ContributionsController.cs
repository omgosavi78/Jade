using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InfoSphere.DTOs;
using InfoSphere.Services;

namespace InfoSphere.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContributionsController : ControllerBase
    {
        private readonly IContributionService _contributionService;

        public ContributionsController(IContributionService contributionService)
        {
            _contributionService = contributionService;
        }

        [HttpGet]
        [Authorize(Roles = "super_admin,content_admin,reviewer")]
        public async Task<ActionResult<IEnumerable<ContributionDto>>> GetContributions()
        {
            var contributions = await _contributionService.GetContributionsAsync();
            return Ok(contributions);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ContributionDto>> GetContribution(long id)
        {
            var contribution = await _contributionService.GetContributionByIdAsync(id);
            if (contribution == null)
            {
                return NotFound();
            }

            return Ok(contribution);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ContributionDto>> CreateContribution([FromBody] CreateContributionRequest request)
        {
            var userId = GetCurrentUserId();
            var userType = GetCurrentUserType();

            if (userType != "employee")
            {
                return Forbid();
            }

            var contribution = await _contributionService.CreateContributionAsync(request, userId);
            return CreatedAtAction(nameof(GetContribution), new { id = contribution.ContributionId }, contribution);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ContributionDto>> UpdateContribution(long id, [FromBody] CreateContributionRequest request)
        {
            var userId = GetCurrentUserId();
            var userType = GetCurrentUserType();

            if (userType != "employee")
            {
                return Forbid();
            }

            var contribution = await _contributionService.UpdateContributionAsync(id, request, userId);
            if (contribution == null)
            {
                return NotFound();
            }

            return Ok(contribution);
        }

        [HttpPatch("{id}/review")]
        [Authorize(Roles = "super_admin,content_admin,reviewer")]
        public async Task<ActionResult<ContributionDto>> ReviewContribution(long id, [FromBody] ReviewContributionRequest request)
        {
            var adminId = GetCurrentUserId();
            var contribution = await _contributionService.ReviewContributionAsync(id, request, adminId);
            if (contribution == null)
            {
                return NotFound();
            }

            return Ok(contribution);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> DeleteContribution(long id)
        {
            var userId = GetCurrentUserId();
            var userType = GetCurrentUserType();

            if (userType != "employee")
            {
                return Forbid();
            }

            var result = await _contributionService.DeleteContributionAsync(id, userId);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        private long GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("sub")?.Value;
            return long.Parse(userIdClaim ?? "0");
        }

        private string GetCurrentUserType()
        {
            return User.FindFirst("type")?.Value ?? "";
        }
    }
}

