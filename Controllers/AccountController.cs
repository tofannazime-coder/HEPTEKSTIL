using System;
using System.Security.Claims;
using HEPTEKSTIL.Models;
using HEPTEKSTIL.ViewModels;
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AccountController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new AppUser
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            UserName = model.Email
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);

            TransferGuestCartToUser(user.Id);

            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            Console.WriteLine($"Identity hata kodu: {error.Code}");

            var message = error.Code switch
            {
                "PasswordRequiresNonAlphanumeric" =>
                    "Şifre en az bir özel karakter içermelidir.",

                "PasswordRequiresDigit" =>
                    "Şifre en az bir rakam içermelidir.",

                "DuplicateUserName" =>
                    "Bu e-posta adresi zaten kayıtlı.",

                "PasswordRequiresUpper" =>
                    "Şifre en az bir büyük harf içermelidir.",

                _ => error.Description
            };

            ModelState.AddModelError(string.Empty, message);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false
        );

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                TransferGuestCartToUser(user.Id);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Geçersiz giriş denemesi.");
        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var orders = await _context.Orders
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> OrderDetails(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null)
        {
            return NotFound();
        }

        var reviewedProductIds = await _context.ProductReviews
            .Where(r => r.UserId == userId)
            .Select(r => r.ProductId)
            .ToListAsync();

        ViewBag.ReviewedProductIds = reviewedProductIds;

        return View(order);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order == null)
        {
            return NotFound();
        }

        if (order.OrderStatus != "Beklemede")
        {
            TempData["Error"] = "Yalnızca beklemedeki siparişleri iptal edebilirsiniz.";
            return RedirectToAction(nameof(OrderDetails), new { id });
        }

        order.OrderStatus = "İptal Edildi";

        await _context.SaveChangesAsync();

        TempData["Success"] = "Siparişiniz başarıyla iptal edildi.";

        return RedirectToAction(nameof(MyOrders));
    }

    private void TransferGuestCartToUser(string userId)
    {
        var guestCart = HttpContext.Session
            .GetObject<List<CartItem>>("Cart_Guest");

        if (guestCart == null || !guestCart.Any())
        {
            return;
        }

        var userCartKey = $"Cart_{userId}";

        var userCart = HttpContext.Session
            .GetObject<List<CartItem>>(userCartKey) ?? new List<CartItem>();

        foreach (var guestItem in guestCart)
        {
            var existingItem = userCart
                .FirstOrDefault(x => x.ProductId == guestItem.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += guestItem.Quantity;
            }
            else
            {
                userCart.Add(guestItem);
            }
        }

        HttpContext.Session.SetObject(userCartKey, userCart);
        HttpContext.Session.Remove("Cart_Guest");
    }



    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
        {
            return BadRequest();
        }

        var model = new ResetPasswordViewModel
        {
            Email = email,
            Token = token
        };

        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return NotFound();
        }

        var result = await _userManager.ResetPasswordAsync(
            user,
            model.Token,
            model.NewPassword
        );

        if (result.Succeeded)
        {
            return View("ResetPasswordSuccess");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }




    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Bu e-posta adresiyle kayıtlı kullanıcı bulunamadı.");
            return View(model);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        var resetLink = Url.Action(
            "ResetPassword",
            "Account",
            new { email = user.Email, token },
            Request.Scheme
        );

        ViewBag.ResetLink = resetLink;

        return View("ForgotPasswordConfirmation");
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        // Sepeti ve kuponu silmiyoruz.
        HttpContext.Session.Remove("CheckoutInfo");

        return RedirectToAction("Index", "Home");
    }
}
