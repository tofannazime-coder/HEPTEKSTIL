using System;
using System.ComponentModel.DataAnnotations;

namespace HEPTEKSTIL.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage= "E-posta alanı boş geçilemez.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre alanı boş geçilemez.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; } 

}
