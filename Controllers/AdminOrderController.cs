
using HEPTEKSTIL.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Controllers;

[Authorize(Roles = "Admin")]
public class AdminOrderController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminOrderController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Tüm siparişleri listeler.
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    // Siparişin detaylarını görüntüler.
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _context.Orders
            .Include(x => x.OrderItems)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // Sipariş durumunu günceller.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        var allowedStatuses = new[]
        {
            "Beklemede",
            "Hazırlanıyor",
            "Kargoya Verildi",
            "Teslim Edildi",
            "İptal Edildi"
        };

        if (!allowedStatuses.Contains(status))
        {
            return BadRequest("Geçersiz sipariş durumu.");
        }

        order.OrderStatus = status;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Sipariş durumu güncellendi.";

        return RedirectToAction(nameof(Index));
    }
}
