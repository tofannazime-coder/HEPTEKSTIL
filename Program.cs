
using HEPTEKSTIL.Data;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using HEPTEKSTIL.Interfaces;
using HEPTEKSTIL.Repositories;
using HEPTEKSTIL.Services;
using HEPTEKSTIL.Services.Interfaces;
using HEPTEKSTIL.Models;
using Microsoft.AspNetCore.Identity;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı için ApplicationDbContext'i ekledik
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

// Generic Repository yapısını projeye tanıttık
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// ProductService'i projeye tanıttık
builder.Services.AddScoped<IProductService, ProductService>();

// CategoryService'i projeye tanıttık
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Veritabanı bağlantısını ekledik
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Sepet işlemleri için Session özelliğini ekledik
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Identity kullanıcı sistemini projeye tanıttık
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddErrorDescriber<TurkishIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

var cultureInfo = new CultureInfo("tr-TR");

CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("tr-TR"),
    SupportedCultures = new[] { cultureInfo },
    SupportedUICultures = new[] { cultureInfo }
});

// Admin rolünü oluştur
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Mevcut kullanıcıya Admin yetkisi ver
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<AppUser>>();

    var adminEmail = "tofannazime@gmail.com";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser != null)
    {
        var isAdmin = await userManager.IsInRoleAsync(adminUser, "Admin");
        Console.WriteLine($"Kullanıcı Admin mi? {isAdmin}");
    }

    if (adminUser != null && !await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
}



app.UseStaticFiles();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

// Identity hata mesajlarını Türkçeleştiren sınıf
public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError PasswordRequiresNonAlphanumeric()
    {
        return new IdentityError
        {
            Code = "PasswordRequiresNonAlphanumeric",
            Description = "Şifre en az bir özel karakter içermelidir."
        };
    }


    public override IdentityError PasswordRequiresDigit()
    {
        return new IdentityError
        {
            Code = "PasswordRequiresDigit",
            Description = "Şifre en az bir rakam içermelidir."
        };
    }

    public override IdentityError PasswordRequiresUpper()
    {
        return new IdentityError
        {
            Code = "PasswordRequiresUpper",
            Description = "Şifre en az bir büyük harf içermelidir."
        };
    }


    public override IdentityError DuplicateUserName(string userName)
    {
        return new IdentityError
        {
            Code = "DuplicateUserName",
            Description = "Bu e-posta adresi zaten kayıtlı."
        };
    }
}
