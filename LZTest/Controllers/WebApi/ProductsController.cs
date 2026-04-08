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

    /// <summary>
    /// Retrieves a paginated list of products with an optional search query.
    /// </summary>
    /// <param name="page">The page number to retrieve. Defaults to 1 if not specified.</param>
    /// <param name="searchQuery">An optional search query to filter the products. If null or empty, retrieves all products.</param>
    /// <returns>A task representing the asynchronous operation. The task result contains an IActionResult wrapping the paginated list of products.</returns>
    [HttpGet("list")]
    public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] string? searchQuery = null)
    {
        var products = await _productsService.GetProducts(page, searchQuery);
        return Ok(products);
    }

    /// <summary>
    /// Retrieves the details of a specific product by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the product to retrieve.</param>
    /// <returns>A task representing the asynchronous operation. The task result contains an IActionResult wrapping the product details, or a NotFound result if the product does not exist.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductDetails([FromRoute] int id)
    {
        var product = await _productsService.GetProductDetails(id);
        if (product == null)
        {
            return NotFound();
        }
        
        return Ok(product);
    }
}