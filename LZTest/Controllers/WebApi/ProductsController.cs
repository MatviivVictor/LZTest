using LZTest.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LZTest.Controllers.WebApi;

[ApiController]
[Route("api/[controller]")]
public class ProductsController: ControllerBase
{
    private readonly IProductsService _productsService;
    
    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }
    
    [HttpGet("list")]
    public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery]string? searchQuery = null)
    {
        var products = await _productsService.GetProducts(page, searchQuery);
        return Ok(products);
    }
}