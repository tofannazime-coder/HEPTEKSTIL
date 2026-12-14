
using HEPTEKSTIL.DTOs;
using HEPTEKSTIL.Interfaces;
using HEPTEKSTIL.Models;
using HEPTEKSTIL.Services.Interfaces;

namespace HEPTEKSTIL.Services;

public class CategoryService : ICategoryService
{
    // Kategori işlemlerini Generic Repository üzerinden yapıyoruz.
    private readonly IGenericRepository<Category> _categoryRepository;

    // Repository bağlantısını constructor üzerinden alıyoruz.
    public CategoryService(IGenericRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    // Tüm kategorileri getirip CategoryDto nesnelerine dönüştürüyoruz.
    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ImageUrl = c.ImageUrl
        }).ToList();
    }

    // ID değerine göre kategori getiriyoruz.
    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return null;

        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl
        };
    }

    // Yeni kategori ekliyoruz.
    public async Task AddCategoryAsync(CategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl
        };

        await _categoryRepository.AddAsync(category);
    }

    // Mevcut kategoriyi güncelliyoruz.
    public async Task UpdateCategoryAsync(CategoryDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.Id);

        if (category == null)
            return;

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.ImageUrl = dto.ImageUrl;

        await _categoryRepository.Update(category);
    }

    // ID değerine göre kategoriyi siliyoruz.
    public async Task DeleteCategoryAsync(int id)
    {
        await _categoryRepository.Delete(id);
    }
}
