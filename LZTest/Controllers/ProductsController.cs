using LZTest.Application.Interfaces;
using LZTest.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace LZTest.Controllers;

public class ProductsController : Controller
{
    private readonly IProductsService _productsService;

    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }
    
    public async Task<IActionResult> Index()
    {
        ViewData["ProductsExist"] = await _productsService.ProductsExist();
        return View();
    }

    public async Task<IActionResult> Imports(int id)
    {
        await _productsService.ImportProducts();
        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productsService.GetProductDetails(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }
}