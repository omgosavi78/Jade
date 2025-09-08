using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InfoSphere.DTOs;
using InfoSphere.Services;

namespace InfoSphere.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoliciesController : ControllerBase
    {
        private readonly IPolicyService _policyService;

        public PoliciesController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PolicyDto>>> GetPolicies([FromQuery] long? categoryId, [FromQuery] string? q)
        {
            var searchRequest = new PolicySearchRequest
            {
                CategoryId = categoryId,
                Query = q
            };

            var policies = await _policyService.GetPoliciesAsync(searchRequest);
            return Ok(policies);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PolicyDto>> GetPolicy(long id)
        {
            var policy = await _policyService.GetPolicyByIdAsync(id);
            if (policy == null)
            {
                return NotFound();
            }

            return Ok(policy);
        }

        [HttpPost]
        [Authorize(Roles = "super_admin,content_admin")]
        public async Task<ActionResult<PolicyDto>> CreatePolicy([FromBody] CreatePolicyRequest request)
        {
            var adminId = GetCurrentAdminId();
            var policy = await _policyService.CreatePolicyAsync(request, adminId);
            return CreatedAtAction(nameof(GetPolicy), new { id = policy.PolicyId }, policy);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "super_admin,content_admin")]
        public async Task<ActionResult<PolicyDto>> UpdatePolicy(long id, [FromBody] UpdatePolicyRequest request)
        {
            var adminId = GetCurrentAdminId();
            var policy = await _policyService.UpdatePolicyAsync(id, request, adminId);
            if (policy == null)
            {
                return NotFound();
            }

            return Ok(policy);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "super_admin")]
        public async Task<ActionResult> DeletePolicy(long id)
        {
            var result = await _policyService.DeletePolicyAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("{id}/toggle-publish")]
        [Authorize(Roles = "super_admin,content_admin")]
        public async Task<ActionResult> TogglePublish(long id)
        {
            var adminId = GetCurrentAdminId();
            var result = await _policyService.TogglePublishAsync(id, adminId);
            if (!result)
            {
                return NotFound();
            }

            return Ok();
        }

        private long GetCurrentAdminId()
        {
            var userIdClaim = User.FindFirst("sub")?.Value;
            return long.Parse(userIdClaim ?? "0");
        }
    }
}

