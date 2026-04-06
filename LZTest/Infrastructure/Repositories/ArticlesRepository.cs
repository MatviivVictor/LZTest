using LZTest.Application.Models;
using LZTest.Domain.Entries;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LZTest.Infrastructure.Repositories;

public class ArticlesRepository : IArticlesRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ITagsRepository _tagsRepository;

    public ArticlesRepository(ApplicationDbContext context, ITagsRepository tagsRepository)
    {
        _context = context;
        _tagsRepository = tagsRepository;
    }

    public IQueryable<Article> GetArticlesList(string? searchQuery)
    {
        var query = _context.Articles
            .Include(a => a.Tags)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.ToLower();
            query = query.Where(a => EF.Functions.Like(a.Title, $"%{searchQuery}%"));
        }

        return query;
    }

    public IQueryable<Article> GetArticlesListByTag(string tag)
    {
        var query = _context.Tags.Include(x => x.Articles)
            .ThenInclude(a => a.Tags)
            .Where(x => x.Name == tag)
            .SelectMany(x => x.Articles)
            .AsQueryable();

        return query;
    }

    public Task<Article?> GetArticleById(int id)
    {
        var result = _context.Articles.Include(a => a.Tags).FirstOrDefaultAsync(a => a.Id == id);
        return result;
    }

    public async Task<Article> Create(ArticleCommonRequest request)
    {
        var tags = await _tagsRepository.GetOrCreateTags(request.Tags.Split(' ').Select(x => x.Trim().Trim('#'))
            .ToArray());
        var article = new Article
        {
            Title = request.Title,
            Content = request.Content,
            CreateDate = GetDate(request.CreateDate),
            PublishedStatus = request.PublishedStatus,
            Tags = tags
        };
        _context.Articles.Add(article);

        await _context.SaveChangesAsync();
        return article;
    }

    public async Task<bool> DeleteArticle(int id)
    {
        var artile = await _context.Articles.FirstOrDefaultAsync(a => a.Id == id);
        if (artile == null)
        {
            return false;
        }
        _context.Articles.Remove(artile);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Article?> UpdateArticle(int id, ArticleCommonRequest request)
    {
        var article = await _context.Articles
            .Include(a => a.Tags)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (article==null)
        {
            return null;
        }
        
        var tags = await _tagsRepository.GetOrCreateTags(request.Tags.Split(' ').Select(x => x.Trim().Trim('#'))
            .ToArray());
        article.Title = request.Title;
        article.Content = request.Content;
        article.CreateDate = GetDate(request.CreateDate);
        article.PublishedStatus = request.PublishedStatus;
        article.Tags = tags;
        _context.Articles.Update(article);
        await _context.SaveChangesAsync();
        return article;
    }

    private DateTime GetDate(string requestCreateDate)
    {
        if (!DateTime.TryParse(requestCreateDate, out var localDate))
            return DateTime.UtcNow;

        return DateTime.SpecifyKind(localDate, DateTimeKind.Local).ToUniversalTime();
    }
}