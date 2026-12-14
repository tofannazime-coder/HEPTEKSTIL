
using HEPTEKSTIL.DTOs;

namespace HEPTEKSTIL.Services.Interfaces;

public interface ICategoryService
{
    
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
    Task AddCategoryAsync(CategoryDto category);
    Task UpdateCategoryAsync(CategoryDto category);
    Task DeleteCategoryAsync(int id);
}
