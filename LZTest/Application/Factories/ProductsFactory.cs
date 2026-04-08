using LZTest.Application.Models;
using LZTest.Domain.Entries;

namespace LZTest.Application.Factories;

public static class ProductsFactory
{
    public static ProductItemModel CreateProductItemModel(Product product) => new ProductItemModel
    {
        Id = product.Id,
        Title = product.Title,
        Price = product.Price,
        Description = product.Description,
        Category = product.Category,
        Image = product.Image
    };
}