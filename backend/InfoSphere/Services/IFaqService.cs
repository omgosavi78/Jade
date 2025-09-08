using InfoSphere.DTOs;

namespace InfoSphere.Services
{
    public interface IFaqService
    {
        Task<IEnumerable<FaqDto>> GetFaqsAsync();
        Task<FaqDto?> GetFaqByIdAsync(long id);
        Task<FaqDto> CreateFaqAsync(CreateFaqRequest request, long adminId);
        Task<FaqDto?> UpdateFaqAsync(long id, UpdateFaqRequest request, long adminId);
        Task<bool> DeleteFaqAsync(long id);
    }
}

