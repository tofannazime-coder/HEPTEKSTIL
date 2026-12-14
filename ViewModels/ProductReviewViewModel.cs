
using System.ComponentModel.DataAnnotations;

namespace HEPTEKSTIL.ViewModels;

public class ProductReviewViewModel
{
    public int ProductId { get; set; }

    public int OrderId { get; set; }

    [Range(1, 5, ErrorMessage = "Lütfen 1 ile 5 arasında puan veriniz.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Yorum alanı boş bırakılamaz.")]
    [StringLength(500, ErrorMessage = "Yorum en fazla 500 karakter olabilir.")]
    public string Comment { get; set; } = string.Empty;
}
