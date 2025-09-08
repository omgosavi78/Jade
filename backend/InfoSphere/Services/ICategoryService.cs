using InfoSphere.DTOs;

namespace InfoSphere.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(long id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryRequest request);
        Task<CategoryDto?> UpdateCategoryAsync(long id, UpdateCategoryRequest request);
        Task<bool> DeleteCategoryAsync(long id);
    }
}

