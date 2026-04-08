using LZTest.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LZTest.Controllers;

public class ProductsController : Controller
{
    private readonly IProductsService _productsService;

    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }

    // GET
    public IActionResult Index()
    {
        var products = _productsService.GetProducts(1, null);
        return View(products);
    }
    
    public async Task<IActionResult> Imports(int id)
    {
        await _productsService.ImportProducts();
        return RedirectToAction(nameof(Index));
    }
}