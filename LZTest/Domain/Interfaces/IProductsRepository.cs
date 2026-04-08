using LZTest.Domain.Entries;

namespace LZTest.Domain.Interfaces;

public interface IProductsRepository
{
    IQueryable<Product> GetProducts(string? searchQuery);
    Task CreateOrUpdateProducts(params Product[] products);
    Task<Product?> GetProductById(int id);
    Task<bool> ProductsExist();
}