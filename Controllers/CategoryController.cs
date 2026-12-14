using System;
using HEPTEKSTIL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HEPTEKSTIL.Controllers;

public class CategoryController :  Controller
{
    private readonly IProductService _productService;

    public CategoryController(IProductService productService)
    {
        _productService = productService;
    }

    //Seçilen kayegoriye ait ürünleri listeler.
    public async Task<IActionResult> Details(int id)
    {
        var products = await _productService.GetProductsByCategoryAsync(id);
        return View(products);
    }
}
