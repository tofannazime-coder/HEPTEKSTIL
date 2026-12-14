
using System.Security.Claims;
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Extensions;
using HEPTEKSTIL.Models;
using HEPTEKSTIL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HEPTEKSTIL.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ApplicationDbContext _context;

    public CheckoutController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Kullanıcıya özel sepet anahtarı
    private string CartKey => CartSessionKeys.GetCartKey(User);

    // Kullanıcıya özel kupon anahtarı
    private string CouponKey => $"AppliedCoupon_{CartKey}";

    // Teslimat bilgileri sayfası
    [HttpGet]
    public IActionResult Index()
    {
        return View(new CheckoutViewModel());
    }

    // Teslimat bilgilerini kontrol et
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cart = HttpContext.Session.GetObject<List<CartItem>>(CartKey);

        if (cart == null || !cart.Any())
        {
            TempData["Error"] = "Sepetiniz boş.";
            return RedirectToAction("Index", "Cart");
        }

        var productIds = cart.Select(x => x.ProductId).Distinct().ToList();

        var products = await _context.Products
            .Where(x => productIds.Contains(x.Id))
            .ToListAsync();

        if (products.Count != productIds.Count)
        {
            TempData["Error"] =
                "Sepetinizde artık mevcut olmayan ürünler var.";

            return RedirectToAction("Index", "Cart");
        }

        foreach (var item in cart)
        {
            var product = products.First(x => x.Id == item.ProductId);

            if (item.Quantity <= 0 || product.StockQuantity < item.Quantity)
            {
                TempData["Error"] =
                    $"{product.Name} ürünü için yeterli stok bulunmuyor.";

                return RedirectToAction("Index", "Cart");
            }
        }

        HttpContext.Session.SetObject("CheckoutInfo", model);

        return RedirectToAction(nameof(Payment));
    }

    // Ödeme sayfası
    [HttpGet]
    public IActionResult Payment()
    {
        var checkoutInfo =
            HttpContext.Session.GetObject<CheckoutViewModel>("CheckoutInfo");

        var cart =
            HttpContext.Session.GetObject<List<CartItem>>(CartKey);

        if (checkoutInfo == null || cart == null || !cart.Any())
        {
            TempData["Error"] =
                "Ödeme işlemine devam etmek için teslimat bilgilerinizi giriniz.";

            return RedirectToAction(nameof(Index));
        }

        return View(new PaymentViewModel());
    }

    // Ödeme seçimini al ve siparişi oluştur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Payment(PaymentViewModel model)
    {
        var checkoutInfo =
            HttpContext.Session.GetObject<CheckoutViewModel>("CheckoutInfo");

        var cart =
            HttpContext.Session.GetObject<List<CartItem>>(CartKey);

        if (checkoutInfo == null || cart == null || !cart.Any())
        {
            TempData["Error"] =
                "Sipariş bilgileri bulunamadı. Lütfen yeniden deneyiniz.";

            return RedirectToAction(nameof(Index));
        }

        // Geçerli ödeme yöntemini kontrol et
        if (model.PaymentMethod != "Kredi/Banka Kartı" &&
            model.PaymentMethod != "Kapıda Ödeme")
        {
            ModelState.AddModelError(
                nameof(model.PaymentMethod),
                "Lütfen geçerli bir ödeme yöntemi seçiniz.");
        }

        // Kart seçildiyse demo alanlarının doldurulmasını iste
        if (model.PaymentMethod == "Kredi/Banka Kartı")
        {
            if (string.IsNullOrWhiteSpace(model.CardHolderName))
                ModelState.AddModelError(nameof(model.CardHolderName), "Kart üzerindeki ismi giriniz.");

            if (string.IsNullOrWhiteSpace(model.CardNumber))
                ModelState.AddModelError(nameof(model.CardNumber), "Demo kart numarasını giriniz.");

            if (string.IsNullOrWhiteSpace(model.ExpiryDate))
                ModelState.AddModelError(nameof(model.ExpiryDate), "Son kullanma tarihini giriniz.");

            if (string.IsNullOrWhiteSpace(model.CVV))
                ModelState.AddModelError(nameof(model.CVV), "Demo CVV bilgisini giriniz.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var productIds = cart.Select(x => x.ProductId).Distinct().ToList();

            // Güncel ürün ve stok bilgilerini getir
            var products = await _context.Products
                .Where(x => productIds.Contains(x.Id))
                .ToListAsync();

            if (products.Count != productIds.Count)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Sepetinizde artık mevcut olmayan ürünler var.";

                return RedirectToAction("Index", "Cart");
            }

            // Stok kontrolü
            foreach (var item in cart)
            {
                var product = products.First(x => x.Id == item.ProductId);

                if (item.Quantity <= 0 || product.StockQuantity < item.Quantity)
                {
                    await transaction.RollbackAsync();

                    TempData["Error"] =
                        $"{product.Name} ürünü için yeterli stok bulunmuyor.";

                    return RedirectToAction("Index", "Cart");
                }
            }

            // Siparişi oluştur
            var order = new Order
            {
                CustomerName = checkoutInfo.CustomerName,
                CustomerEmail = checkoutInfo.CustomerEmail,
                PhoneNumber = checkoutInfo.PhoneNumber,
                ShippingAddress = checkoutInfo.ShippingAddress,
                OrderDate = DateTime.UtcNow,
                OrderStatus = "Beklemede",
                PaymentMethod = model.PaymentMethod,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            // Sipariş ürünlerini ekle ve stokları güncelle
            foreach (var item in cart)
            {
                var product = products.First(x => x.Id == item.ProductId);

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                product.StockQuantity -= item.Quantity;
            }

            // İndirim öncesi toplam tutar
            var subtotal = order.OrderItems
                .Sum(x => x.UnitPrice * x.Quantity);

            // Kullanıcıya özel kuponu getir
            var couponCode = HttpContext.Session.GetString(CouponKey);

            decimal discount = 0;

            if (!string.IsNullOrWhiteSpace(couponCode))
            {
                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == couponCode);

                var today = DateTime.Today;

                // Kuponun geçerliliğini tekrar kontrol et
                if (coupon == null ||
                    !coupon.IsActive ||
                    today < coupon.StartDate.Date ||
                    today > coupon.EndDate.Date ||
                    (coupon.UsageLimit.HasValue &&
                     coupon.UsedCount >= coupon.UsageLimit.Value) ||
                    subtotal < coupon.MinimumOrderAmount)
                {
                    await transaction.RollbackAsync();

                    HttpContext.Session.Remove(CouponKey);

                    TempData["Error"] =
                        "Kupon artık geçerli değil. Lütfen sepetinizi kontrol ediniz.";

                    return RedirectToAction("Index", "Cart");
                }

                // İndirim tutarını hesapla
                if (coupon.DiscountType == "Percentage")
                {
                    discount = subtotal * coupon.DiscountValue / 100;
                }
                else if (coupon.DiscountType == "Fixed")
                {
                    discount = coupon.DiscountValue;
                }

                discount = Math.Min(discount, subtotal);

                // Kupon kullanım sayısını artır
                coupon.UsedCount++;

                // Kupon bilgilerini siparişe kaydet
                order.CouponId = coupon.Id;
                order.CouponCode = coupon.Code;
                order.DiscountAmount = discount;
            }

            // İndirim sonrası ödenecek tutar
            order.TotalAmount = subtotal - discount;

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // Başarılı siparişten sonra yalnızca bu kullanıcının sepetini temizle
            HttpContext.Session.Remove("CheckoutInfo");
            HttpContext.Session.Remove(CouponKey);
            HttpContext.Session.SetObject(CartKey, new List<CartItem>());

            return View("Success", order);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();

            TempData["Error"] =
                "Sipariş oluşturulurken bir hata meydana geldi.";

            return RedirectToAction("Index", "Cart");
        }
    }
}
