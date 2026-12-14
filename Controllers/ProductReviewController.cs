
using System.Security.Claims;
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Models;
using HEPTEKSTIL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Controllers;

[Authorize]
public class ProductReviewController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductReviewController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductReviewViewModel model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Challenge();

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Lütfen puanınızı ve yorumunuzu kontrol edin.";
            return RedirectToAction("OrderDetails", "Account", new { id = model.OrderId });
        }

        // Siparişin gerçekten bu kullanıcıya ait olduğunu kontrol et.
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == model.OrderId && o.UserId == userId);

        if (order == null)
            return NotFound();

        // Sipariş teslim edilmiş ve ürün bu siparişin içinde olmalı.
        if (order.OrderStatus != "Teslim Edildi" ||
            !order.OrderItems.Any(item => item.ProductId == model.ProductId))
        {
            TempData["Error"] = "Yalnızca teslim edilmiş siparişinizdeki ürünleri değerlendirebilirsiniz.";
            return RedirectToAction("OrderDetails", "Account", new { id = model.OrderId });
        }

        var productExists = await _context.Products
            .AnyAsync(p => p.Id == model.ProductId);

        if (!productExists)
            return NotFound();

        // Kullanıcı aynı ürünü daha önce değerlendirmiş mi?
        var alreadyReviewed = await _context.ProductReviews
            .AnyAsync(r => r.ProductId == model.ProductId && r.UserId == userId);

        if (alreadyReviewed)
        {
            TempData["Error"] = "Bu ürünü daha önce değerlendirdiniz.";
            return RedirectToAction("OrderDetails", "Account", new { id = model.OrderId });
        }

        var review = new ProductReview
        {
            ProductId = model.ProductId,
            UserId = userId,
            Rating = model.Rating,
            Comment = model.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProductReviews.Add(review);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Değerlendirmeniz başarıyla kaydedildi.";

        return RedirectToAction("OrderDetails", "Account", new { id = model.OrderId });
    }
}
