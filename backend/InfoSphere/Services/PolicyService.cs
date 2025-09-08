using Microsoft.EntityFrameworkCore;
using InfoSphere.Data;
using InfoSphere.DTOs;
using InfoSphere.Models;

namespace InfoSphere.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly InfoSphereContext _context;

        public PolicyService(InfoSphereContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PolicyDto>> GetPoliciesAsync(PolicySearchRequest? searchRequest = null)
        {
            var query = _context.Policies
                .Include(p => p.Category)
                .Where(p => p.IsPublished) // Only return published policies for public endpoint
                .AsQueryable();

            if (searchRequest != null)
            {
                if (searchRequest.CategoryId.HasValue)
                {
                    query = query.Where(p => p.CategoryId == searchRequest.CategoryId.Value);
                }

                if (!string.IsNullOrEmpty(searchRequest.Query))
                {
                    query = query.Where(p => p.Title.Contains(searchRequest.Query) || 
                                           (p.Summary != null && p.Summary.Contains(searchRequest.Query)));
                }
            }

            return await query
                .OrderByDescending(p => p.UpdatedAt)
                .Select(p => new PolicyDto
                {
                    PolicyId = p.PolicyId,
                    Title = p.Title,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    Summary = p.Summary,
                    PolicyUrl = p.PolicyUrl,
                    Version = p.Version,
                    EffectiveDate = p.EffectiveDate,
                    IsPublished = p.IsPublished,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<PolicyDto?> GetPolicyByIdAsync(long id)
        {
            var policy = await _context.Policies
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.PolicyId == id);

            if (policy == null) return null;

            return new PolicyDto
            {
                PolicyId = policy.PolicyId,
                Title = policy.Title,
                CategoryId = policy.CategoryId,
                CategoryName = policy.Category.Name,
                Summary = policy.Summary,
                PolicyUrl = policy.PolicyUrl,
                Version = policy.Version,
                EffectiveDate = policy.EffectiveDate,
                IsPublished = policy.IsPublished,
                CreatedAt = policy.CreatedAt,
                UpdatedAt = policy.UpdatedAt
            };
        }

        public async Task<PolicyDto> CreatePolicyAsync(CreatePolicyRequest request, long adminId)
        {
            // Check if admin exists before setting foreign key
            var adminExists = adminId > 0 && await _context.Admins.AnyAsync(a => a.AdminId == adminId);
            
            var policy = new Policy
            {
                Title = request.Title,
                CategoryId = request.CategoryId,
                Summary = request.Summary,
                PolicyUrl = request.PolicyUrl,
                Version = request.Version,
                EffectiveDate = request.EffectiveDate,
                IsPublished = request.IsPublished,
                CreatedByAdmin = adminExists ? adminId : null,
                UpdatedByAdmin = adminExists ? adminId : null
            };

            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();

            var createdPolicy = await _context.Policies
                .Include(p => p.Category)
                .FirstAsync(p => p.PolicyId == policy.PolicyId);

            return new PolicyDto
            {
                PolicyId = createdPolicy.PolicyId,
                Title = createdPolicy.Title,
                CategoryId = createdPolicy.CategoryId,
                CategoryName = createdPolicy.Category.Name,
                Summary = createdPolicy.Summary,
                PolicyUrl = createdPolicy.PolicyUrl,
                Version = createdPolicy.Version,
                EffectiveDate = createdPolicy.EffectiveDate,
                IsPublished = createdPolicy.IsPublished,
                CreatedAt = createdPolicy.CreatedAt,
                UpdatedAt = createdPolicy.UpdatedAt
            };
        }

        public async Task<PolicyDto?> UpdatePolicyAsync(long id, UpdatePolicyRequest request, long adminId)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null) return null;

            policy.Title = request.Title;
            policy.CategoryId = request.CategoryId;
            policy.Summary = request.Summary;
            policy.PolicyUrl = request.PolicyUrl;
            policy.Version = request.Version;
            policy.EffectiveDate = request.EffectiveDate;
            policy.IsPublished = request.IsPublished;
            policy.UpdatedByAdmin = adminId;
            policy.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedPolicy = await _context.Policies
                .Include(p => p.Category)
                .FirstAsync(p => p.PolicyId == policy.PolicyId);

            return new PolicyDto
            {
                PolicyId = updatedPolicy.PolicyId,
                Title = updatedPolicy.Title,
                CategoryId = updatedPolicy.CategoryId,
                CategoryName = updatedPolicy.Category.Name,
                Summary = updatedPolicy.Summary,
                PolicyUrl = updatedPolicy.PolicyUrl,
                Version = updatedPolicy.Version,
                EffectiveDate = updatedPolicy.EffectiveDate,
                IsPublished = updatedPolicy.IsPublished,
                CreatedAt = updatedPolicy.CreatedAt,
                UpdatedAt = updatedPolicy.UpdatedAt
            };
        }

        public async Task<bool> DeletePolicyAsync(long id)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null) return false;

            _context.Policies.Remove(policy);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TogglePublishAsync(long id, long adminId)
        {
            var policy = await _context.Policies.FindAsync(id);
            if (policy == null) return false;

            policy.IsPublished = !policy.IsPublished;
            policy.UpdatedByAdmin = adminId;
            policy.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}

