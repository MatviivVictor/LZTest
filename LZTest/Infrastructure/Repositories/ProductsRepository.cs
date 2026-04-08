using LZTest.Domain.Entries;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LZTest.Infrastructure.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly ApplicationDbContext _context;

    public ProductsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Product> GetProducts(string? searchQuery)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrEmpty(searchQuery))
        {
            query = query.Where(x =>
                EF.Functions.ILike(x.Title, $"%{searchQuery}%") ||
                EF.Functions.ILike(x.Description, $"%{searchQuery}%")||
                EF.Functions.ILike(x.Category, $"%{searchQuery}%"));
        }

        return query.OrderByDescending(x => x.Id);
    }

    public async Task CreateOrUpdateProducts(params Product[] products)
    {
        var ids = products.Select(x => x.FakeStoreId).ToArray();
        var existsProducts = await _context.Products.Where(x => ids.Contains(x.FakeStoreId)).ToListAsync();

        foreach (var product in products)
        {
            var entity = existsProducts.FirstOrDefault(x => x.FakeStoreId == product.FakeStoreId);
            if (entity == null)
            {
                _context.Products.Add(product);
                continue;
            }

            entity.Title = product.Title;
            entity.Price = product.Price;
            entity.Description = product.Description;
            entity.Category = product.Category;
            entity.Image = product.Image;
        }

        await _context.SaveChangesAsync();
    }

    public Task<Product?> GetProductById(int id)
    {
        return _context.Products.FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<bool> ProductsExist()
    {
        return _context.Products.AnyAsync();
    }
}