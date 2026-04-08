using LZTest.Application.Extensions;
using LZTest.Application.Factories;
using LZTest.Application.Interfaces;
using LZTest.Application.Models;
using LZTest.Domain.Entries;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Services.FakeStore;
using Microsoft.EntityFrameworkCore;

namespace LZTest.Application.Services;

public class ProductsService : IProductsService
{
    private const int ProductsPerPage = 25;
    private readonly IProductsRepository _productsRepository;
    private readonly FakeStoreService _fakeStoreService;

    public ProductsService(IProductsRepository productsRepository, FakeStoreService fakeStoreService)
    {
        _productsRepository = productsRepository;
        _fakeStoreService = fakeStoreService;
    }

    public async Task<ProductsListResponseModel> GetProducts(int page, string? searchQuery)
    {
        page = page < 1 ? 1 : page;
        
        var query = _productsRepository.GetProducts( searchQuery);
        var total = await query.CountAsync();

        var hasNextPage = total > (page * ProductsPerPage);

        var articles = await query
            .ApplyPagination(page, ProductsPerPage)
            .ToListAsync();

        return new ProductsListResponseModel
        {
            Page = page,
            HasNextPage = hasNextPage,
            SearchQuery = searchQuery,
            Products = articles.Select(ProductsFactory.CreateProductItemModel)
                .ToList(),
        };
    }

    public async Task ImportProducts()
    {
        var products = await _fakeStoreService.GetProducts();
        var entities = products.Select(p => new Product
        {
            FakeStoreId = p.Id,
            Title = p.Title,
            Price = p.Price,
            Description = p.Description,
            Category = p.Category,
            Image = p.Image
        }).ToArray();
        await _productsRepository.CreateOrUpdateProducts(entities);
    }
}