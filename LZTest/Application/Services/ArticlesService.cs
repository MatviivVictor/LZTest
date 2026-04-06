using LZTest.Application.Factories;
using LZTest.Application.Interfaces;
using LZTest.Application.Models;
using LZTest.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using LZTest.Application.Extensions;

namespace LZTest.Application.Services;

public class ArticlesService : IArticlesService
{
    private const int ArticlesPerPage = 25;
    private readonly IArticlesRepository _articlesRepository;

    public ArticlesService(IArticlesRepository articlesRepository)
    {
        _articlesRepository = articlesRepository;
    }

    public async Task<ArticlesListResponseModel> GetArticlesList(int page, string? searchQuery)
    {
        page = page < 1 ? 1 : page;
        var query = _articlesRepository.GetArticlesList(searchQuery);

        var total = await query.CountAsync();

        var hasNextPage = total > (page * ArticlesPerPage);

        var articles = await query
            .ApplyPagination(page, ArticlesPerPage)
            .ToListAsync();

        return new ArticlesListResponseModel
        {
            Page = page,
            HasNextPage = hasNextPage,
            SearchQuery = searchQuery,
            Articles = articles.Select(ArticlesFactory.CreateArticleItemModel)
                .ToList(),
        };
    }

    public async Task<ArticlesListResponseModel> GetArticlesListByTag(string tag, int page)
    {
        page = page < 1 ? 1 : page;
        var query = _articlesRepository.GetArticlesListByTag(tag);

        var total = await query.CountAsync();

        var hasNextPage = total > (page * ArticlesPerPage);
        
        var articles = await query
            .ApplyPagination(page, ArticlesPerPage)
            .ToListAsync();

        return new ArticlesListResponseModel
        {
            Page = page,
            HasNextPage = hasNextPage,
            Articles = articles.Select(ArticlesFactory.CreateArticleItemModel)
                .ToList(),
        };
    }

    public async Task<ArticleItemModel?> GetArticleDetails(int id)
    {
        var article = await _articlesRepository.GetArticleById(id);
        return article != null ? ArticlesFactory.CreateArticleItemModel(article) : null;
    }

    public async Task<ArticleItemModel> CreateArticle(ArticleCommonRequest request)
    {
        var result = await _articlesRepository.Create(request);
        return ArticlesFactory.CreateArticleItemModel(result);
    }

    public async Task<bool> DeleteArticle(int id)
    {
        var result = await _articlesRepository.DeleteArticle(id);
        return result;
    }

    public async Task<ArticleItemModel?> UpdateArticle(int id, ArticleCommonRequest request)
    {
        var article = await _articlesRepository.UpdateArticle(id, request);
        return article != null ? ArticlesFactory.CreateArticleItemModel(article) : null;
    }
}