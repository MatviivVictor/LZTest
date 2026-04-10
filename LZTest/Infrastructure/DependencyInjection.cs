using LZTest.Application.Interfaces;
using LZTest.Application.Services;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Data;
using LZTest.Infrastructure.Repositories;
using LZTest.Infrastructure.Services.FakeStore;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace LZTest.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration,
        PostgreSqlContainer postgreContainer)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.EnableDetailedErrors(true);
            options.UseNpgsql(postgreContainer.GetConnectionString(), npgsql => { npgsql.CommandTimeout(30); });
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