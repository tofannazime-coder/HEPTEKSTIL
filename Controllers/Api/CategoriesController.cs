
using HEPTEKSTIL.DTOs;
using HEPTEKSTIL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HEPTEKSTIL.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // Tüm kategorileri listeler.
    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();

        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        return Ok(category);
    }

    // Yeni kategori ekler.
    [HttpPost]
    public async Task<IActionResult> Create(CategoryDto category)
    {
        await _categoryService.AddCategoryAsync(category);

        return Ok("Kategori başarıyla eklendi.");
    }

    // Mevcut kategoriyi günceller.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CategoryDto category)
    {
        if (id != category.Id)
        {
            return BadRequest("Kategori ID'si uyuşmuyor.");
        }

        var existingCategory = await _categoryService.GetCategoryByIdAsync(id);

        if (existingCategory == null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        await _categoryService.UpdateCategoryAsync(category);

        return Ok("Kategori başarıyla güncellendi.");
    }

    // ID değerine göre kategoriyi siler.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
        {
            return NotFound("Kategori bulunamadı.");
        }

        await _categoryService.DeleteCategoryAsync(id);

        return Ok("Kategori başarıyla silindi.");
    }
}
