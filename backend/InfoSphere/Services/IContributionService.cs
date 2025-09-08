using InfoSphere.DTOs;

namespace InfoSphere.Services
{
    public interface IContributionService
    {
        Task<IEnumerable<ContributionDto>> GetContributionsAsync();
        Task<ContributionDto?> GetContributionByIdAsync(long id);
        Task<ContributionDto> CreateContributionAsync(CreateContributionRequest request, long employeeId);
        Task<ContributionDto?> UpdateContributionAsync(long id, CreateContributionRequest request, long employeeId);
        Task<ContributionDto?> ReviewContributionAsync(long id, ReviewContributionRequest request, long adminId);
        Task<bool> DeleteContributionAsync(long id, long employeeId);
    }
}

