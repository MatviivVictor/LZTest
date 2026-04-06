using LZTest.Application.Models;

namespace LZTest.Application.Interfaces;

public interface IArticlesService
{
    Task<ArticlesListResponseModel> GetArticlesList(int page, string? searchQuery);
    Task<ArticlesListResponseModel> GetArticlesListByTag(string tag, int page);
    Task<ArticleItemModel?> GetArticleDetails(int id);
    Task<ArticleItemModel> CreateArticle(ArticleCommonRequest request);
    Task<bool> DeleteArticle(int id);
    Task<ArticleItemModel?> UpdateArticle(int id, ArticleCommonRequest request);
}