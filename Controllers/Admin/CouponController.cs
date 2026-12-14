
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class CouponController : Controller
{
    private readonly ApplicationDbContext _context;

    public CouponController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Kuponları listele
    public async Task<IActionResult> Index()
    {
        var coupons = await _context.Coupons
            .OrderByDescending(c => c.Id)
            .ToListAsync();

        return View("~/Views/Admin/Coupon/Index.cshtml", coupons);
    }

    // Kupon oluşturma sayfası
    [HttpGet]
    public IActionResult Create()
    {
        // Yeni kupon varsayılan olarak pasif oluşturulur.
        return View(
            "~/Views/Admin/Coupon/Create.cshtml",
            new Coupon { IsActive = false });
    }

    // Yeni kuponu kaydet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Coupon coupon)
    {
        coupon.Code = coupon.Code.Trim().ToUpperInvariant();

        if (coupon.DiscountType != "Percentage" &&
            coupon.DiscountType != "Fixed")
        {
            ModelState.AddModelError(
                nameof(coupon.DiscountType),
                "Geçersiz indirim türü.");
        }

        if (coupon.StartDate > coupon.EndDate)
        {
            ModelState.AddModelError(
                nameof(coupon.EndDate),
                "Bitiş tarihi başlangıç tarihinden önce olamaz.");
        }

        var codeExists = await _context.Coupons
            .AnyAsync(c => c.Code == coupon.Code);

        if (codeExists)
        {
            ModelState.AddModelError(
                nameof(coupon.Code),
                "Bu kupon kodu zaten kullanılıyor.");
        }

        if (!ModelState.IsValid)
        {
            return View("~/Views/Admin/Coupon/Create.cshtml", coupon);
        }

        _context.Coupons.Add(coupon);
        await _context.SaveChangesAsync();

        TempData["Success"] = coupon.IsActive
            ? "Kupon başarıyla oluşturuldu ve aktifleştirildi."
            : "Kupon başarıyla oluşturuldu. Şu anda pasif.";

        return RedirectToAction(nameof(Index));
    }

    // Kuponu aktifleştir
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var coupon = await _context.Coupons.FindAsync(id);

        if (coupon == null)
            return NotFound();

        coupon.IsActive = true;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Kupon başarıyla aktifleştirildi.";

        return RedirectToAction(nameof(Index));
    }

    // Kuponu pasifleştir
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var coupon = await _context.Coupons.FindAsync(id);

        if (coupon == null)
            return NotFound();

        coupon.IsActive = false;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Kupon başarıyla pasife alındı.";

        return RedirectToAction(nameof(Index));
    }
}
