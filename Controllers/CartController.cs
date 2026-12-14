
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Extensions;
using HEPTEKSTIL.Models;
using HEPTEKSTIL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Controllers;

public class CartController : Controller
{
    private readonly IProductService _productService;
    private readonly ApplicationDbContext _context;

    public CartController(
        IProductService productService,
        ApplicationDbContext context)
    {
        _productService = productService;
        _context = context;
    }

    // Kullanıcıya özel sepet anahtarı
    private string CartKey => CartSessionKeys.GetCartKey(User);

    // Kullanıcıya özel kupon anahtarı
    private string CouponKey => $"AppliedCoupon_{CartKey}";

    public async Task<IActionResult> Index()
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();

        await SetCouponInformation(cart);

        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId)
    {
        var product = await _productService.GetProductByIdAsync(productId);

        if (product == null)
            return RedirectToAction("Index", "Home");

        var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();

        var cartItem = cart.FirstOrDefault(x => x.ProductId == productId);

        if (cartItem != null)
        {
            cartItem.Quantity++;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = 1
            });
        }

        HttpContext.Session.SetObject(CartKey, cart);

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult RemoveFromCart(int productId)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();

        var cartItem = cart.FirstOrDefault(x => x.ProductId == productId);

        if (cartItem != null)
            cart.Remove(cartItem);

        HttpContext.Session.SetObject(CartKey, cart);

        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();

        var cartItem = cart.FirstOrDefault(x => x.ProductId == productId);

        if (cartItem != null)
        {
            if (quantity <= 0)
                cart.Remove(cartItem);
            else
                cartItem.Quantity = quantity;
        }

        HttpContext.Session.SetObject(CartKey, cart);

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyCoupon(string couponCode)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey)
                   ?? new List<CartItem>();

        if (!cart.Any())
        {
            TempData["Error"] = "Sepetiniz boş.";
            return RedirectToAction("Index");
        }

        var code = couponCode?.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(code))
        {
            TempData["Error"] = "Lütfen kupon kodunu giriniz.";
            return RedirectToAction("Index");
        }

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(c => c.Code == code);

        if (coupon == null || !coupon.IsActive)
        {
            TempData["Error"] = "Kupon kodu geçersiz veya kullanım dışı.";
            return RedirectToAction("Index");
        }

        var today = DateTime.Today;

        if (today < coupon.StartDate.Date || today > coupon.EndDate.Date)
        {
            TempData["Error"] = "Bu kuponun kullanım tarihi geçerli değil.";
            return RedirectToAction("Index");
        }

        if (coupon.UsageLimit.HasValue &&
            coupon.UsedCount >= coupon.UsageLimit.Value)
        {
            TempData["Error"] = "Bu kuponun kullanım limiti dolmuş.";
            return RedirectToAction("Index");
        }

        var subtotal = cart.Sum(x => x.Price * x.Quantity);

        if (subtotal < coupon.MinimumOrderAmount)
        {
            TempData["Error"] =
                $"Bu kupon için minimum sepet tutarı {coupon.MinimumOrderAmount:N2} TL olmalıdır.";

            return RedirectToAction("Index");
        }

        HttpContext.Session.SetString(CouponKey, coupon.Code);

        TempData["Success"] = "Kupon başarıyla uygulandı.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveCoupon()
    {
        HttpContext.Session.Remove(CouponKey);

        TempData["Success"] = "Kupon sepetinizden kaldırıldı.";

        return RedirectToAction("Index");
    }

    private async Task SetCouponInformation(List<CartItem> cart)
    {
        var subtotal = cart.Sum(x => x.Price * x.Quantity);

        var couponCode = HttpContext.Session.GetString(CouponKey);

        Coupon? coupon = null;

        if (!string.IsNullOrEmpty(couponCode))
        {
            coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == couponCode);
        }

        var discount = 0m;

        if (coupon != null &&
            coupon.IsActive &&
            DateTime.Today >= coupon.StartDate.Date &&
            DateTime.Today <= coupon.EndDate.Date &&
            (!coupon.UsageLimit.HasValue ||
             coupon.UsedCount < coupon.UsageLimit.Value) &&
            subtotal >= coupon.MinimumOrderAmount)
        {
            discount = coupon.DiscountType == "Percentage"
                ? subtotal * coupon.DiscountValue / 100
                : coupon.DiscountValue;

            discount = Math.Min(discount, subtotal);
        }
        else if (coupon != null)
        {
            HttpContext.Session.Remove(CouponKey);
            coupon = null;
        }

        ViewBag.Subtotal = subtotal;
        ViewBag.Coupon = coupon;
        ViewBag.Discount = discount;
        ViewBag.GrandTotal = subtotal - discount;
    }
}
