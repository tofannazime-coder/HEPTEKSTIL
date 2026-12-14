using System;
using HEPTEKSTIL.DTOs;

namespace HEPTEKSTIL.ViewModels;

public class HomeViewModel
{
    public IEnumerable<ProductDto> Products { get; set; } = new List<ProductDto>();
    public IEnumerable<CategoryDto> Categories { get; set; } = new List<CategoryDto>();

    public string PageTitle { get; set; } = "HEP TEKSTIL";
}
