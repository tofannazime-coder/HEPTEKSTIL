
using System.ComponentModel.DataAnnotations;

namespace HEPTEKSTIL.Models;

public class Coupon
{
    public int Id { get; set; }

    [Required]
    public string Code { get; set; } = string.Empty;

    // Percentage veya Fixed
    [Required]
    public string DiscountType { get; set; } = "Percentage";

    [Range(0.01, 100000)]
    public decimal DiscountValue { get; set; }

    public decimal MinimumOrderAmount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int? UsageLimit { get; set; }

    public int UsedCount { get; set; }

    public bool IsActive { get; set; } = true;
}
