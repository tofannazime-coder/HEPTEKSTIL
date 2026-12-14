using System;

namespace HEPTEKSTIL.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>(); // Bir kategorinin birden fazla ürüne sahip olabileceğini belirtmek için ICollection<Product> kullanıyoruz.

}
