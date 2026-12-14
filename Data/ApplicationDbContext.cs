using HEPTEKSTIL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace HEPTEKSTIL.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Ürünler tablosu
    public DbSet<Product> Products { get; set; }

    // Kategoriler tablosu
    public DbSet<Category> Categories { get; set; }

    // Siparişler tablosu
    public DbSet<Order> Orders { get; set; }

    // Sipariş detayları tablosu
    public DbSet<OrderItem> OrderItems { get; set; }

    // Ürün yorumları tablosu
    public DbSet<ProductReview> ProductReviews { get; set; }
    // Favoriler tablosu
    public DbSet<Favorite> Favorites { get; set; }
    
    // Kuponlar tablosu
    public DbSet<Coupon> Coupons { get; set; }

    // Başlangıç kategorileri
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Favorite>()
    .HasIndex(f => new { f.UserId, f.ProductId })
    .IsUnique();

        base.OnModelCreating(modelBuilder);
        // Bir kullanıcı aynı ürünü yalnızca bir kez değerlendirebilir.
        modelBuilder.Entity<ProductReview>()
            .HasIndex(r => new { r.ProductId, r.UserId })
            .IsUnique();
        modelBuilder.Entity<Category>().HasData(

     new Category { Id = 1, Name = "Kazak", Description = "Kazak ürünleri", ImageUrl = "/images/categories/kazak.jpg" },
     new Category { Id = 2, Name = "Elbise", Description = "Kadın elbise modelleri", ImageUrl = "/images/categories/elbise.jpg" },
     new Category { Id = 3, Name = "Alt-Üst Takım", Description = "Alt-üst takım ürünleri", ImageUrl = "/images/categories/alt-ust-takim.jpg" },
     new Category { Id = 4, Name = "Plaj Elbisesi", Description = "Plaj elbisesi modelleri", ImageUrl = "/images/categories/plaj-elbisesi.jpg" },
     new Category { Id = 5, Name = "Büyük Beden Pantolon", Description = "Büyük beden pantolon ürünleri", ImageUrl = "/images/categories/buyuk-beden-pantolon.jpg" },
     new Category { Id = 6, Name = "Hırka", Description = "Kadın hırka modelleri", ImageUrl = "/images/categories/hirka.jpg" },
     new Category { Id = 7, Name = "Süveter", Description = "Kadın süveter modelleri", ImageUrl = "/images/categories/suveter.jpg" },
     new Category { Id = 8, Name = "Büyük Beden Kazak", Description = "Büyük beden kazak modelleri", ImageUrl = "/images/categories/buyuk-beden-kazak.jpg" }
 );
    }
}
