using System;

namespace HEPTEKSTIL.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public string? CategoryName { get; set; }
    public string Description { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    

}
