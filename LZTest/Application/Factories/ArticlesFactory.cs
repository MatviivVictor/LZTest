using LZTest.Application.Models;
using LZTest.Domain.Entries;
using Microsoft.OpenApi.Extensions;

namespace LZTest.Application.Factories;

public static class ArticlesFactory
{
    public static ArticleItemModel CreateArticleItemModel(Article article)  => new ArticleItemModel()
    {
        Id = article.Id,
        Title = article.Title,
        Content = article.Content,
        CreateDate = article.CreateDate,
        PublishedStatus = article.PublishedStatus.ToString(),
        Tags = article.Tags.Select(x => x.Name).ToList()
    };
}