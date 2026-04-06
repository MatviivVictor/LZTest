using LZTest.Application.Models;
using LZTest.Domain.Entries;

namespace LZTest.Domain.Interfaces;

public interface IArticlesRepository
{
    IQueryable<Article> GetArticlesList(string? searchQuery);
    IQueryable<Article> GetArticlesListByTag(string tag);
    Task<Article?> GetArticleById(int id);
    Task<Article> Create(ArticleCommonRequest request);
    Task<bool> DeleteArticle(int id);
    Task<Article?> UpdateArticle(int id, ArticleCommonRequest request);
}