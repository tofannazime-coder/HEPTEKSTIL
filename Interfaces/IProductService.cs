using HEPTEKSTIL.DTOs;

namespace HEPTEKSTIL.Services.Interfaces;

public interface IProductService
{
    // Belirtilen kategoriye ait ürünleri listeler.
    Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId);
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();

    Task<ProductDto?> GetProductByIdAsync(int id);

    Task AddProductAsync(CreateProductDto product);

    Task UpdateProductAsync(UpdateProductDto product);

    Task DeleteProductAsync(int id);

    // Belirli bir arama terimi ile ürünleri arar.
    Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
}