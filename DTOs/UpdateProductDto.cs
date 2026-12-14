
using System.ComponentModel.DataAnnotations;

namespace HEPTEKSTIL.DTOs;

public class UpdateProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ürün açıklaması zorunludur.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
    [Range(typeof(decimal), "0.01", "9999999",
    ErrorMessage = "Fiyat 0,01 TL'den büyük olmalıdır.",
    ParseLimitsInInvariantCulture = true)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue,
        ErrorMessage = "Stok miktarı negatif olamaz.")]
    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Lütfen bir kategori seçin.")]
    public int CategoryId { get; set; }
}
