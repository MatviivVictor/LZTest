using LZTest.Application.Interfaces;
using LZTest.Application.Services;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Data;
using LZTest.Infrastructure.Repositories;
using LZTest.Infrastructure.Services.FakeStore;
using Microsoft.EntityFrameworkCore;

namespace LZTest.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>((services, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.EnableDetailedErrors(true);
            options.UseNpgsql(connectionString, npgsql => { npgsql.CommandTimeout(30); });
        });

        services.AddScoped<IArticlesRepository, ArticlesRepository>();
        services.AddScoped<IArticlesService, ArticlesService>();
        services.AddScoped<ITagsRepository, TagsRepository>();

        services.AddHttpClient("FakeStoreClient", client => client.BaseAddress = new Uri("https://fakestoreapi.com/"));
        services.AddScoped<IFakeStoreService, FakeStoreService>();
        services.AddScoped<IProductsRepository, ProductsRepository>();
        services.AddScoped<IProductsService, ProductsService>();
    }
}