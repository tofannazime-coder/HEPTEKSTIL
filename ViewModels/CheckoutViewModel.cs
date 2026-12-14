using System.ComponentModel.DataAnnotations;

namespace HEPTEKSTIL.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Ad soyad alanı boş bırakılamaz.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası boş bırakılamaz.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Teslimat adresi boş bırakılamaz.")]
    public string ShippingAddress { get; set; } = string.Empty;
}