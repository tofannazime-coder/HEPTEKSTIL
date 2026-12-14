
namespace HEPTEKSTIL.ViewModels;

public class PaymentViewModel
{
    public string PaymentMethod { get; set; } = string.Empty;

    public string? CardHolderName { get; set; }

    public string? CardNumber { get; set; }

    public string? ExpiryDate { get; set; }

    public string? CVV { get; set; }
}
