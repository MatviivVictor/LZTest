using LZTest.Application.Models;

namespace LZTest.Application.Interfaces;

public interface IProductsService
{
    Task<ProductsListResponseModel> GetProducts(int page, string? searchQuery);
    Task ImportProducts();
    Task<ProductItemModel?> GetProductDetails(int id);
    Task<bool> ProductsExist();
}