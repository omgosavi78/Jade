using InfoSphere.DTOs;

namespace InfoSphere.Services
{
    public interface IPolicyService
    {
        Task<IEnumerable<PolicyDto>> GetPoliciesAsync(PolicySearchRequest? searchRequest = null);
        Task<PolicyDto?> GetPolicyByIdAsync(long id);
        Task<PolicyDto> CreatePolicyAsync(CreatePolicyRequest request, long adminId);
        Task<PolicyDto?> UpdatePolicyAsync(long id, UpdatePolicyRequest request, long adminId);
        Task<bool> DeletePolicyAsync(long id);
        Task<bool> TogglePublishAsync(long id, long adminId);
    }
}

