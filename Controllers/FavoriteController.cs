
using System.Security.Claims;
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Controllers;

[Authorize]
public class FavoriteController : Controller
{
    private readonly ApplicationDbContext _context;

    public FavoriteController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Kullanıcının favorilerini listele.
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var favorites = await _context.Favorites
            .Include(f => f.Product)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.Id)
            .ToListAsync();

        return View(favorites);
    }

    // Ürünü favorilere ekle veya favorilerden çıkar.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int productId, string? returnUrl)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Challenge();

        var productExists = await _context.Products
            .AnyAsync(p => p.Id == productId);

        if (!productExists)
            return NotFound();

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f =>
                f.UserId == userId &&
                f.ProductId == productId);

        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
        }
        else
        {
            _context.Favorites.Add(new Favorite
            {
                UserId = userId,
                ProductId = productId
            });
        }

        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }
}
