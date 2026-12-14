using System;
using HEPTEKSTIL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using HEPTEKSTIL.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HEPTEKSTIL.Controllers;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductController(
    IProductService productService,
    ICategoryService categoryService,
    ApplicationDbContext context)
    {
        _productService = productService;
        _categoryService = categoryService;
        _context = context;
    }


    // Ürünleri listeler, arama ve kategori filtrelemesi yapar.

    public async Task<IActionResult> Index(
        string? searchTerm,
        int? categoryId,
        string? sortOrder)
    {
        var products = await _productService.GetAllProductsAsync();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            products = await _productService.SearchProductsAsync(searchTerm);

        if (categoryId.HasValue)
            products = products.Where(p => p.CategoryId == categoryId.Value);

        products = sortOrder switch
        {
            "price_asc" => products.OrderBy(p => p.Price),
            "price_desc" => products.OrderByDescending(p => p.Price),
            _ => products
        };

        // Giriş yapan kullanıcının favori ürünlerini getir.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var favoriteProductIds = new List<int>();

        if (userId != null)
        {
            favoriteProductIds = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.ProductId)
                .ToListAsync();
        }

        ViewBag.FavoriteProductIds = favoriteProductIds;

        ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.SearchTerm = searchTerm;
        ViewBag.SortOrder = sortOrder;

        return View(products);
    }


    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        var reviews = await _context.ProductReviews
            .Include(r => r.User)
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewBag.Reviews = reviews;

        ViewBag.AverageRating = reviews.Any()
            ? reviews.Average(r => r.Rating)
            : 0;

        // Kullanıcının giriş yapıp yapmadığını ve teslim edilmiş siparişini kontrol et.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var canReview = false;
        var hasReviewed = false;

        if (userId != null)
        {
            canReview = await _context.Orders
                .AnyAsync(o =>
                    o.UserId == userId &&
                    o.OrderStatus == "Teslim Edildi" &&
                    o.OrderItems.Any(item => item.ProductId == id));

            hasReviewed = await _context.ProductReviews
                .AnyAsync(r =>
                    r.ProductId == id &&
                    r.UserId == userId);
        }

        ViewBag.CanReview = canReview;
        ViewBag.HasReviewed = hasReviewed;

        return View(product);
    }



}
