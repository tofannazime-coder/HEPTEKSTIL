using HEPTEKSTIL.Interfaces;
using HEPTEKSTIL.Models;
using HEPTEKSTIL.DTOs;
using HEPTEKSTIL.Services.Interfaces;

namespace HEPTEKSTIL.Services;

public class ProductService : IProductService
{
    private readonly IGenericRepository<Product> _productRepository;

    public ProductService(IGenericRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync("Category");

        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            CategoryId = p.CategoryId,
            Name = p.Name,
            Price = p.Price,
            ImageUrl = p.ImageUrl,
            CategoryName = p.Category?.Name,
            StockQuantity = p.StockQuantity
        }).ToList();
    }

    // Seçilen kategoriye ait ürünleri listeliyoruz.
    public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
    {
        var products = await _productRepository.GetAllAsync("Category");

        return products
            .Where(p => p.CategoryId == categoryId)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name,
                StockQuantity = p.StockQuantity
            })
            .ToList();
    }

    // Ürün adına göre arama yapıyoruz.
    public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
    {
        var products = await _productRepository.GetAllAsync("Category");

        return products
            .Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .Select(p => new ProductDto
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name,
                StockQuantity = p.StockQuantity
            })
            .ToList();
    }

    // ID değerine göre ürünü buluyoruz.
    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id, "Category");

        if (product == null)
            return null;

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            CategoryName = product.Category?.Name,
            CategoryId = product.CategoryId
        };
    }

    // Yeni ürün eklemek için CreateProductDto kullanıyoruz.
    public async Task AddProductAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId
        };

        await _productRepository.AddAsync(product);
    }

    // Mevcut ürünü güncellemek için UpdateProductDto kullanıyoruz.
    public async Task UpdateProductAsync(UpdateProductDto dto)
    {
        var product = await _productRepository.GetByIdAsync(dto.Id);

        if (product == null)
            return;

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.ImageUrl = dto.ImageUrl;
        product.CategoryId = dto.CategoryId;

        await _productRepository.Update(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        await _productRepository.Delete(id);
    }
}
