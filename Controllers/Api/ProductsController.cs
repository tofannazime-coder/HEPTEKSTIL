
using HEPTEKSTIL.DTOs;
using HEPTEKSTIL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HEPTEKSTIL.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // Tüm ürünleri listeler.
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _productService.GetAllProductsAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound("Ürün bulunamadı.");
        }

        return Ok(product);
    }

    // Seçilen kategoriye ait ürünleri listeler.
    [HttpGet("category/{categoryId}")]
    public async Task<IActionResult> GetProductsByCategory(int categoryId)
    {
        var products = await _productService.GetProductsByCategoryAsync(categoryId);

        return Ok(products);
    }

    // Ürün adına göre arama yapar.
    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts([FromQuery] string searchTerm)
    {
        var products = await _productService.SearchProductsAsync(searchTerm);

        return Ok(products);
    }

    // Yeni ürün ekler.
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto product)
    {
        // Gelen DTO bilgilerini servis aracılığıyla kaydeder.
        await _productService.AddProductAsync(product);

        return Ok("Ürün başarıyla eklendi.");
    }

    // Mevcut ürünü günceller.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto product)
    {
        if (id != product.Id)
        {
            return BadRequest("Ürün ID'si uyuşmuyor.");
        }

        var existingProduct = await _productService.GetProductByIdAsync(id);

        if (existingProduct == null)
        {
            return NotFound("Ürün bulunamadı.");
        }

        await _productService.UpdateProductAsync(product);

        return Ok("Ürün başarıyla güncellendi.");
    }

    // ID değerine göre ürünü siler.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound("Ürün bulunamadı.");
        }

        await _productService.DeleteProductAsync(id);

        return Ok("Ürün başarıyla silindi.");
    }
}
