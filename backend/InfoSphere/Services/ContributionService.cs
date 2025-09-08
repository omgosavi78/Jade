using Microsoft.EntityFrameworkCore;
using InfoSphere.Data;
using InfoSphere.DTOs;
using InfoSphere.Models;

namespace InfoSphere.Services
{
    public class ContributionService : IContributionService
    {
        private readonly InfoSphereContext _context;

        public ContributionService(InfoSphereContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ContributionDto>> GetContributionsAsync()
        {
            return await _context.Contributions
                .Include(c => c.Employee)
                .Include(c => c.SuggestedCategory)
                .Include(c => c.ReviewedByAdminNavigation)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ContributionDto
                {
                    ContributionId = c.ContributionId,
                    EmployeeId = c.EmployeeId,
                    EmployeeName = c.Employee.FullName,
                    Title = c.Title,
                    Description = c.Description,
                    SuggestedCategoryId = c.SuggestedCategoryId,
                    SuggestedCategoryName = c.SuggestedCategory != null ? c.SuggestedCategory.Name : null,
                    SuggestedPolicyUrl = c.SuggestedPolicyUrl,
                    Status = c.Status,
                    ReviewedByAdmin = c.ReviewedByAdmin,
                    ReviewNote = c.ReviewNote,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    ReviewedAt = c.ReviewedAt
                })
                .ToListAsync();
        }

        public async Task<ContributionDto?> GetContributionByIdAsync(long id)
        {
            var contribution = await _context.Contributions
                .Include(c => c.Employee)
                .Include(c => c.SuggestedCategory)
                .Include(c => c.ReviewedByAdminNavigation)
                .FirstOrDefaultAsync(c => c.ContributionId == id);

            if (contribution == null) return null;

            return new ContributionDto
            {
                ContributionId = contribution.ContributionId,
                EmployeeId = contribution.EmployeeId,
                EmployeeName = contribution.Employee.FullName,
                Title = contribution.Title,
                Description = contribution.Description,
                SuggestedCategoryId = contribution.SuggestedCategoryId,
                SuggestedCategoryName = contribution.SuggestedCategory != null ? contribution.SuggestedCategory.Name : null,
                SuggestedPolicyUrl = contribution.SuggestedPolicyUrl,
                Status = contribution.Status,
                ReviewedByAdmin = contribution.ReviewedByAdmin,
                ReviewNote = contribution.ReviewNote,
                CreatedAt = contribution.CreatedAt,
                UpdatedAt = contribution.UpdatedAt,
                ReviewedAt = contribution.ReviewedAt
            };
        }

        public async Task<ContributionDto> CreateContributionAsync(CreateContributionRequest request, long employeeId)
        {
            var contribution = new Contribution
            {
                EmployeeId = employeeId,
                Title = request.Title,
                Description = request.Description,
                SuggestedCategoryId = request.SuggestedCategoryId,
                SuggestedPolicyUrl = request.SuggestedPolicyUrl
            };

            _context.Contributions.Add(contribution);
            await _context.SaveChangesAsync();

            // Log activity
            var activity = new EmployeeActivity
            {
                EmployeeId = employeeId,
                ActivityType = "submit_contribution",
                OccurredAt = DateTime.UtcNow
            };
            _context.EmployeeActivities.Add(activity);
            await _context.SaveChangesAsync();

            var createdContribution = await _context.Contributions
                .Include(c => c.Employee)
                .Include(c => c.SuggestedCategory)
                .FirstAsync(c => c.ContributionId == contribution.ContributionId);

            return new ContributionDto
            {
                ContributionId = createdContribution.ContributionId,
                EmployeeId = createdContribution.EmployeeId,
                EmployeeName = createdContribution.Employee.FullName,
                Title = createdContribution.Title,
                Description = createdContribution.Description,
                SuggestedCategoryId = createdContribution.SuggestedCategoryId,
                SuggestedCategoryName = createdContribution.SuggestedCategory != null ? createdContribution.SuggestedCategory.Name : null,
                SuggestedPolicyUrl = createdContribution.SuggestedPolicyUrl,
                Status = createdContribution.Status,
                ReviewedByAdmin = createdContribution.ReviewedByAdmin,
                ReviewNote = createdContribution.ReviewNote,
                CreatedAt = createdContribution.CreatedAt,
                UpdatedAt = createdContribution.UpdatedAt,
                ReviewedAt = createdContribution.ReviewedAt
            };
        }

        public async Task<ContributionDto?> UpdateContributionAsync(long id, CreateContributionRequest request, long employeeId)
        {
            var contribution = await _context.Contributions
                .FirstOrDefaultAsync(c => c.ContributionId == id && c.EmployeeId == employeeId);

            if (contribution == null) return null;

            contribution.Title = request.Title;
            contribution.Description = request.Description;
            contribution.SuggestedCategoryId = request.SuggestedCategoryId;
            contribution.SuggestedPolicyUrl = request.SuggestedPolicyUrl;
            contribution.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updatedContribution = await _context.Contributions
                .Include(c => c.Employee)
                .Include(c => c.SuggestedCategory)
                .FirstAsync(c => c.ContributionId == contribution.ContributionId);

            return new ContributionDto
            {
                ContributionId = updatedContribution.ContributionId,
                EmployeeId = updatedContribution.EmployeeId,
                EmployeeName = updatedContribution.Employee.FullName,
                Title = updatedContribution.Title,
                Description = updatedContribution.Description,
                SuggestedCategoryId = updatedContribution.SuggestedCategoryId,
                SuggestedCategoryName = updatedContribution.SuggestedCategory != null ? updatedContribution.SuggestedCategory.Name : null,
                SuggestedPolicyUrl = updatedContribution.SuggestedPolicyUrl,
                Status = updatedContribution.Status,
                ReviewedByAdmin = updatedContribution.ReviewedByAdmin,
                ReviewNote = updatedContribution.ReviewNote,
                CreatedAt = updatedContribution.CreatedAt,
                UpdatedAt = updatedContribution.UpdatedAt,
                ReviewedAt = updatedContribution.ReviewedAt
            };
        }

        public async Task<ContributionDto?> ReviewContributionAsync(long id, ReviewContributionRequest request, long adminId)
        {
            var contribution = await _context.Contributions.FindAsync(id);
            if (contribution == null) return null;

            contribution.Status = request.Status;
            contribution.ReviewNote = request.ReviewNote;
            contribution.ReviewedByAdmin = adminId;
            contribution.ReviewedAt = DateTime.UtcNow;
            contribution.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var reviewedContribution = await _context.Contributions
                .Include(c => c.Employee)
                .Include(c => c.SuggestedCategory)
                .Include(c => c.ReviewedByAdminNavigation)
                .FirstAsync(c => c.ContributionId == contribution.ContributionId);

            return new ContributionDto
            {
                ContributionId = reviewedContribution.ContributionId,
                EmployeeId = reviewedContribution.EmployeeId,
                EmployeeName = reviewedContribution.Employee.FullName,
                Title = reviewedContribution.Title,
                Description = reviewedContribution.Description,
                SuggestedCategoryId = reviewedContribution.SuggestedCategoryId,
                SuggestedCategoryName = reviewedContribution.SuggestedCategory != null ? reviewedContribution.SuggestedCategory.Name : null,
                SuggestedPolicyUrl = reviewedContribution.SuggestedPolicyUrl,
                Status = reviewedContribution.Status,
                ReviewedByAdmin = reviewedContribution.ReviewedByAdmin,
                ReviewNote = reviewedContribution.ReviewNote,
                CreatedAt = reviewedContribution.CreatedAt,
                UpdatedAt = reviewedContribution.UpdatedAt,
                ReviewedAt = reviewedContribution.ReviewedAt
            };
        }

        public async Task<bool> DeleteContributionAsync(long id, long employeeId)
        {
            var contribution = await _context.Contributions
                .FirstOrDefaultAsync(c => c.ContributionId == id && c.EmployeeId == employeeId);

            if (contribution == null) return false;

            _context.Contributions.Remove(contribution);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

