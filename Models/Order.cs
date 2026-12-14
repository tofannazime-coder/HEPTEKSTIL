
namespace HEPTEKSTIL.Models;

public class Order
{
    // Siparişin içerisindeki ürünleri tutar.
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string? UserId { get; set; }
    public AppUser? User { get; set; }

    public string CustomerEmail { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string ShippingAddress { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // Ürünlerin indirim öncesi toplam tutarı.
    public decimal TotalAmount { get; set; }

    // Kullanılan kupon bilgileri.
    public int? CouponId { get; set; }
    public string? CouponCode { get; set; }
    public decimal DiscountAmount { get; set; }

    public string OrderStatus { get; set; } = "Beklemede";

    public string PaymentMethod { get; set; } = string.Empty;
}
